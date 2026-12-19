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

        // Historijska verzija 0 - commit 11961aa
        public async Task<EmailVerifikacijaFirme?> ObradiZahtjevAsync0(int verifikacioniId, bool odobri)
{
    var zahtjev = await _repo.DajPoIdAsync(verifikacioniId);

    if (zahtjev is null || zahtjev.StatusVerifikacije != Domain.Enums.Status.NaCekanju)
        return null;

    // Prosirenje metode - provjera kompletiranosti dokumentacije
    if (odobri)
    {
        string[] obavezniDokumenti =
        {
            zahtjev.Rjesenje,
            zahtjev.PoreznoUvjerenje
        };

        int brojPrilozenih = 0;

        foreach (var dokument in obavezniDokumenti)
        {
            if (!string.IsNullOrWhiteSpace(dokument))
            {
                brojPrilozenih++;
            }
        }

        double procenatKompletiranosti =
            (double)brojPrilozenih / obavezniDokumenti.Length * 100;

        if (procenatKompletiranosti < 100)
            return null;
    }

    zahtjev.ObradiVerifikaciju(odobri);

    if (zahtjev.Firma is not null)
    {
        if (odobri)
        {
            zahtjev.Firma.Ime = zahtjev.OdgovornaOsobaIme;
            zahtjev.Firma.Prezime = zahtjev.OdgovornaOsobaPrezime;
            zahtjev.Firma.AdminVerificirao = true;

            zahtjev.Firma.NazivFirme = zahtjev.NazivFirme;
            zahtjev.Firma.WebStranica = zahtjev.WebStranica;
            zahtjev.Firma.PhoneNumber = zahtjev.KontaktTelefon;

            if (!string.IsNullOrEmpty(zahtjev.Logotip))
                zahtjev.Firma.Slika = zahtjev.Logotip;
        }

        zahtjev.Firma.OsvjeziStatusAktivnosti();
    }

    await _repo.SacuvajAsync();

    if (!odobri)
    {
        if (!string.IsNullOrEmpty(zahtjev.Logotip))
            await _storage.ObrisiPublic(zahtjev.Logotip);

        if (!string.IsNullOrEmpty(zahtjev.LicencaDjelatnosti))
            await _storage.ObrisiPrivate(zahtjev.LicencaDjelatnosti);

        if (!string.IsNullOrEmpty(zahtjev.PoreznoUvjerenje))
            await _storage.ObrisiPrivate(zahtjev.PoreznoUvjerenje);

        if (!string.IsNullOrEmpty(zahtjev.Rjesenje))
            await _storage.ObrisiPrivate(zahtjev.Rjesenje);
    }

    return zahtjev;
}

        // Historijska verzija 1 - commit 189969a
        public async Task<EmailVerifikacijaFirme?> ObradiZahtjevAsync1(int verifikacioniId, bool odobri)
        {
            var zahtjev = await _repo.DajPoIdAsync(verifikacioniId);

            if (zahtjev is null || zahtjev.StatusVerifikacije != Domain.Enums.Status.NaCekanju)
                return null;

            // Code Tuning 1 - eliminacija nepotrebnog niza i petlje
            if (odobri)
            {
                int brojPrilozenih = 0;

                if (!string.IsNullOrWhiteSpace(zahtjev.Rjesenje))
                {
                    brojPrilozenih++;
                }

                if (!string.IsNullOrWhiteSpace(zahtjev.PoreznoUvjerenje))
                {
                    brojPrilozenih++;
                }

                double procenatKompletiranosti =
                    (double)brojPrilozenih / 2 * 100;

                if (procenatKompletiranosti < 100)
                    return null;
            }

            zahtjev.ObradiVerifikaciju(odobri);

            if (zahtjev.Firma is not null)
            {
                if (odobri)
                {
                    zahtjev.Firma.Ime = zahtjev.OdgovornaOsobaIme;
                    zahtjev.Firma.Prezime = zahtjev.OdgovornaOsobaPrezime;
                    zahtjev.Firma.AdminVerificirao = true;

                    zahtjev.Firma.NazivFirme = zahtjev.NazivFirme;
                    zahtjev.Firma.WebStranica = zahtjev.WebStranica;
                    zahtjev.Firma.PhoneNumber = zahtjev.KontaktTelefon;

                    if (!string.IsNullOrEmpty(zahtjev.Logotip))
                        zahtjev.Firma.Slika = zahtjev.Logotip;
                }

                zahtjev.Firma.OsvjeziStatusAktivnosti();
            }

            await _repo.SacuvajAsync();

            if (!odobri)
            {
                if (!string.IsNullOrEmpty(zahtjev.Logotip))
                    await _storage.ObrisiPublic(zahtjev.Logotip);

                if (!string.IsNullOrEmpty(zahtjev.LicencaDjelatnosti))
                    await _storage.ObrisiPrivate(zahtjev.LicencaDjelatnosti);

                if (!string.IsNullOrEmpty(zahtjev.PoreznoUvjerenje))
                    await _storage.ObrisiPrivate(zahtjev.PoreznoUvjerenje);

                if (!string.IsNullOrEmpty(zahtjev.Rjesenje))
                    await _storage.ObrisiPrivate(zahtjev.Rjesenje);
            }

            return zahtjev;
        }

        // Historijska verzija 2 - commit 51a34e6
        public async Task<EmailVerifikacijaFirme?> ObradiZahtjevAsync2(int verifikacioniId, bool odobri)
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

            if (zahtjev.Firma is not null)
            {
                if (odobri)
                {
                    zahtjev.Firma.Ime = zahtjev.OdgovornaOsobaIme;
                    zahtjev.Firma.Prezime = zahtjev.OdgovornaOsobaPrezime;
                    zahtjev.Firma.AdminVerificirao = true;

                    zahtjev.Firma.NazivFirme = zahtjev.NazivFirme;
                    zahtjev.Firma.WebStranica = zahtjev.WebStranica;
                    zahtjev.Firma.PhoneNumber = zahtjev.KontaktTelefon;

                    if (!string.IsNullOrEmpty(zahtjev.Logotip))
                        zahtjev.Firma.Slika = zahtjev.Logotip;
                }

                zahtjev.Firma.OsvjeziStatusAktivnosti();
            }

            await _repo.SacuvajAsync();

            if (!odobri)
            {
                if (!string.IsNullOrEmpty(zahtjev.Logotip))
                    await _storage.ObrisiPublic(zahtjev.Logotip);

                if (!string.IsNullOrEmpty(zahtjev.LicencaDjelatnosti))
                    await _storage.ObrisiPrivate(zahtjev.LicencaDjelatnosti);

                if (!string.IsNullOrEmpty(zahtjev.PoreznoUvjerenje))
                    await _storage.ObrisiPrivate(zahtjev.PoreznoUvjerenje);

                if (!string.IsNullOrEmpty(zahtjev.Rjesenje))
                    await _storage.ObrisiPrivate(zahtjev.Rjesenje);
            }

            return zahtjev;
        }

        // Historijska verzija 3 - commit 1d969df
        public async Task<EmailVerifikacijaFirme?> ObradiZahtjevAsync3(int verifikacioniId, bool odobri)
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

