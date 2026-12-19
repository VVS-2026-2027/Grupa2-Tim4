using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Services.Interface;
using PopravkaBa.Domain.Interfaces;
using PopravkaBa.Domain.Models;

namespace PopravkaBa.Application.Services.Implementation
{
    public class VerifikacijaFirmeService : IVerifikacijaFirmeService
    {
        private readonly IVerifikacijaFirmeRepository _repo;
        private readonly IFileStorage _storage;

        public VerifikacijaFirmeService(IVerifikacijaFirmeRepository repo, IFileStorage storage)
        {
            _repo = repo;
            _storage = storage;
        }

        public async Task<EmailVerifikacijaFirme?> DajZadnjiZahtjevAsync(string firmaId)
            => await _repo.DajZadnjuZaFirmuAsync(firmaId);

        public async Task<EmailVerifikacijaFirme> PodnesiZahtjevAsync(PodnesiVerifikacijuDto dto, string firmaId, string adminEmail)
        {
            var zahtjev = new EmailVerifikacijaFirme
            {
                FirmaID = firmaId,
                AdminEmail = adminEmail,
                NazivFirme = dto.NazivFirme,
                JIB = dto.JIB,
                PDVBroj = dto.PDVBroj,
                SjedisteFirme = dto.SjedisteFirme,
                KontaktTelefon = dto.KontaktTelefon,
                RadnoVrijeme = dto.RadnoVrijeme,
                WebStranica = dto.WebStranica,
                OdgovornaOsobaIme = dto.OdgovornaOsobaIme,
                OdgovornaOsobaPrezime = dto.OdgovornaOsobaPrezime,
                OdgovornaOsobaEmail = dto.OdgovornaOsobaEmail,
                OdgovornaOsobaPozicija = dto.OdgovornaOsobaPozicija,
                OdgovornaOsobaTelefon = dto.OdgovornaOsobaTelefon,
                Rjesenje = dto.Rjesenje,
                PoreznoUvjerenje = dto.PoreznoUvjerenje,
                LicencaDjelatnosti = dto.LicencaDjelatnosti,
                Logotip = dto.Logotip ?? string.Empty
            };

            zahtjev.PodnesiVerifikaciju();
            await _repo.DodajAsync(zahtjev);
            return zahtjev;
        }

        public async Task<IEnumerable<EmailVerifikacijaFirme>> DajZahtjeveNaCekanjuAsync()
            => await _repo.DajNaCekanjuAsync();

        // Refaktoring - podjela metode na manje funkcionalne cjeline
        public async Task<EmailVerifikacijaFirme?> ObradiZahtjevAsync(int verifikacioniId, bool odobri)
        {
            var zahtjev = await _repo.DajPoIdAsync(verifikacioniId);

            if (zahtjev is null ||
                zahtjev.StatusVerifikacije != Domain.Enums.Status.NaCekanju)
                return null;

            if (odobri && !DokumentacijaKompletna(zahtjev))
                return null;

            zahtjev.ObradiVerifikaciju(odobri);

            AzurirajFirmu(zahtjev, odobri);

            await _repo.SacuvajAsync();

            if (!odobri)
                await ObrisiDokumentacijuAsync(zahtjev);

            return zahtjev;
        }

        // Extract Method - provjera kompletiranosti dokumentacije
        private static bool DokumentacijaKompletna(EmailVerifikacijaFirme zahtjev)
        {
            return !string.IsNullOrWhiteSpace(zahtjev.Rjesenje) &&
                   !string.IsNullOrWhiteSpace(zahtjev.PoreznoUvjerenje);
        }

        // Extract Method - azuriranje podataka firme
        private static void AzurirajFirmu(EmailVerifikacijaFirme zahtjev, bool odobri)
        {
            var firma = zahtjev.Firma;

            if (firma is null)
                return;

            if (odobri)
            {
                firma.Ime = zahtjev.OdgovornaOsobaIme;
                firma.Prezime = zahtjev.OdgovornaOsobaPrezime;
                firma.AdminVerificirao = true;

                firma.NazivFirme = zahtjev.NazivFirme;
                firma.WebStranica = zahtjev.WebStranica;
                firma.PhoneNumber = zahtjev.KontaktTelefon;

                var logotip = zahtjev.Logotip;

                if (!string.IsNullOrEmpty(logotip))
                    firma.Slika = logotip;
            }

            firma.OsvjeziStatusAktivnosti();
        }

        // Extract Method - brisanje dokumentacije odbijenog zahtjeva
        private async Task ObrisiDokumentacijuAsync(EmailVerifikacijaFirme zahtjev)
        {
            var logotip = zahtjev.Logotip;

            if (!string.IsNullOrEmpty(logotip))
                await _storage.ObrisiPublic(logotip);

            var licenca = zahtjev.LicencaDjelatnosti;

            if (!string.IsNullOrEmpty(licenca))
                await _storage.ObrisiPrivate(licenca);

            var poreznoUvjerenje = zahtjev.PoreznoUvjerenje;

            if (!string.IsNullOrEmpty(poreznoUvjerenje))
                await _storage.ObrisiPrivate(poreznoUvjerenje);

            var rjesenje = zahtjev.Rjesenje;

            if (!string.IsNullOrEmpty(rjesenje))
                await _storage.ObrisiPrivate(rjesenje);
        }
    }
}