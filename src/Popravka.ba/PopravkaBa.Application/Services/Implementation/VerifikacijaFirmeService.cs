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

        public async Task<EmailVerifikacijaFirme?> ObradiZahtjevAsync(int verifikacioniId, bool odobri)
        {
            var zahtjev = await _repo.DajPoIdAsync(verifikacioniId);

            if (zahtjev is null || zahtjev.StatusVerifikacije != Domain.Enums.Status.NaCekanju)
                return null;

            // Code Tuning 2 - eliminacija nepotrebnih racunskih operacija
            if (odobri)
            {
                if (string.IsNullOrWhiteSpace(zahtjev.Rjesenje) ||
                    string.IsNullOrWhiteSpace(zahtjev.PoreznoUvjerenje))
                    return null;
            }

            zahtjev.ObradiVerifikaciju(odobri);

            // Code Tuning 3 - cuvanje referenci u lokalnim varijablama
            var firma = zahtjev.Firma;

            if (firma is not null)
            {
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

            await _repo.SacuvajAsync();

            if (!odobri)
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

            return zahtjev;
        }
    }
}