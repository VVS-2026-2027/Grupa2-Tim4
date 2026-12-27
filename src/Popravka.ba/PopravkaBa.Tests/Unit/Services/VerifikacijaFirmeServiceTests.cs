using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Services.Implementation;
using PopravkaBa.Application.Services.Interface;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Interfaces;
using PopravkaBa.Domain.Models;

namespace PopravkaBa.Tests.Unit.Services
{
    [TestClass]
    public class VerifikacijaFirmeServiceTests
    {
        private Mock<IVerifikacijaFirmeRepository> _repo = null!;
        private Mock<IFileStorage> _storage = null!;
        private VerifikacijaFirmeService _servis = null!;

        [TestInitialize]
        public void Postavi()
        {
            _repo = new Mock<IVerifikacijaFirmeRepository>();
            _storage = new Mock<IFileStorage>();
            _servis = new VerifikacijaFirmeService(_repo.Object, _storage.Object);
        }

        private EmailVerifikacijaFirme PostaviZahtjevNaCekanju(
            int id,
            Firma? firma = null,
            string logotip = "",
            string licenca = "",
            string rjesenje = "",
            string poreznoUvjerenje = "")
        {
            var zahtjev = new EmailVerifikacijaFirme
            {
                NazivFirme = "Popravka d.o.o.",
                OdgovornaOsobaIme = "Amar",
                OdgovornaOsobaPrezime = "Hodžić",
                KontaktTelefon = "061111222",
                Logotip = logotip,
                LicencaDjelatnosti = licenca,
                Rjesenje = rjesenje,
                PoreznoUvjerenje = poreznoUvjerenje,
                Firma = firma
            };

            zahtjev.PodnesiVerifikaciju();
            _repo.Setup(r => r.DajPoIdAsync(id)).ReturnsAsync(zahtjev);

            return zahtjev;
        }

        [TestMethod]
        public async Task DajZadnjiZahtjevAsync_FirmaImaZahtjev_VracaZadnjiZahtjev()
        {
            var zahtjev = new EmailVerifikacijaFirme();
            _repo.Setup(r => r.DajZadnjuZaFirmuAsync("firma-1")).ReturnsAsync(zahtjev);

            var rezultat = await _servis.DajZadnjiZahtjevAsync("firma-1");

            Assert.AreSame(zahtjev, rezultat);
        }

        [TestMethod]
        public async Task DajZadnjiZahtjevAsync_FirmaNemaZahtjev_VracaNull()
        {
            _repo.Setup(r => r.DajZadnjuZaFirmuAsync("firma-2"))
                .ReturnsAsync((EmailVerifikacijaFirme?)null);

            var rezultat = await _servis.DajZadnjiZahtjevAsync("firma-2");

            Assert.IsNull(rezultat);
        }

        [TestMethod]
        public async Task PodnesiZahtjevAsync_ValidanDto_PrenosiPodatkeFirmeUZahtjev()
        {
            var dto = new PodnesiVerifikacijuDto
            {
                NazivFirme = "Popravka d.o.o.",
                JIB = "4200000000001"
            };

            var rezultat = await _servis.PodnesiZahtjevAsync(
                dto, "firma-1", "admin@popravka.ba");

            Assert.AreEqual("firma-1", rezultat.FirmaID);
            Assert.AreEqual("admin@popravka.ba", rezultat.AdminEmail);
            Assert.AreEqual("Popravka d.o.o.", rezultat.NazivFirme);
            Assert.AreEqual("4200000000001", rezultat.JIB);
        }

        [TestMethod]
        public async Task PodnesiZahtjevAsync_BezLogotipa_LogotipJePrazanString()
        {
            var dto = new PodnesiVerifikacijuDto { Logotip = null };

            var rezultat = await _servis.PodnesiZahtjevAsync(
                dto, "firma-1", "admin@popravka.ba");

            Assert.AreEqual(string.Empty, rezultat.Logotip);
        }

        [TestMethod]
        public async Task PodnesiZahtjevAsync_ValidanDto_ZahtjevJeNaCekanju()
        {
            var rezultat = await _servis.PodnesiZahtjevAsync(
                new PodnesiVerifikacijuDto(), "firma-1", "admin@popravka.ba");

            Assert.AreEqual(Status.NaCekanju, rezultat.StatusVerifikacije);
        }

        [TestMethod]
        public async Task PodnesiZahtjevAsync_ValidanDto_SpremaZahtjevUBazu()
        {
            var rezultat = await _servis.PodnesiZahtjevAsync(
                new PodnesiVerifikacijuDto(), "firma-1", "admin@popravka.ba");

            _repo.Verify(r => r.DodajAsync(rezultat), Times.Once);
        }

        // White box: Branch Coverage i Condition Coverage.
        // Slucaj kada zahtjev ne postoji i prvi uslov je tacan.
        [TestMethod]
        public async Task ObradiZahtjevAsync_NepostojeciZahtjev_VracaNull()
        {
            _repo.Setup(r => r.DajPoIdAsync(99))
                .ReturnsAsync((EmailVerifikacijaFirme?)null);

            var rezultat = await _servis.ObradiZahtjevAsync(99, odobri: true);

            Assert.IsNull(rezultat);

            _repo.Verify(r => r.SacuvajAsync(), Times.Never);
        }

        // White box: Condition Coverage.
        // Zahtjev postoji, ali njegov status nije NaCekanju.
        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public async Task ObradiZahtjevAsync_ZahtjevVecObradjen_VracaNullINeSprema(
            bool prethodnaOdluka)
        {
            var zahtjev = PostaviZahtjevNaCekanju(1);
            zahtjev.ObradiVerifikaciju(prethodnaOdluka);

            var rezultat = await _servis.ObradiZahtjevAsync(1, odobri: true);

            Assert.IsNull(rezultat);

            _repo.Verify(r => r.SacuvajAsync(), Times.Never);
        }

        // White box: Statement Coverage.
        // Izvrsavanje naredbi za prenos podataka na firmu.
        [TestMethod]
        public async Task ObradiZahtjevAsync_Odobren_PrenosiPodatkeNaFirmu()
        {
            var firma = new Firma();

            PostaviZahtjevNaCekanju(
                1,
                firma,
                rjesenje: "rjesenje.pdf",
                poreznoUvjerenje: "porezno.pdf");

            var rezultat = await _servis.ObradiZahtjevAsync(1, odobri: true);

            Assert.IsNotNull(rezultat);
            Assert.AreEqual("Amar", firma.Ime);
            Assert.AreEqual("Hodžić", firma.Prezime);
            Assert.AreEqual("Popravka d.o.o.", firma.NazivFirme);
            Assert.AreEqual("061111222", firma.PhoneNumber);
        }

        // White box: Branch Coverage.
        // Odobravanje zahtjeva sa kompletnom dokumentacijom.
        [TestMethod]
        public async Task ObradiZahtjevAsync_Odobren_FirmaJeVerificirana()
        {
            var firma = new Firma();

            PostaviZahtjevNaCekanju(
                1,
                firma,
                rjesenje: "rjesenje.pdf",
                poreznoUvjerenje: "porezno.pdf");

            var rezultat = await _servis.ObradiZahtjevAsync(1, odobri: true);

            Assert.IsNotNull(rezultat);
            Assert.IsTrue(firma.AdminVerificirao);
        }

        // White box: Branch Coverage i Statement Coverage.
        // Odobravanje sa logotipom bez brisanja dokumenata.
        [TestMethod]
        public async Task ObradiZahtjevAsync_Odobren_NeBriseDokumente()
        {
            var firma = new Firma();

            var zahtjev = PostaviZahtjevNaCekanju(
                1,
                firma,
                logotip: "logo.png",
                licenca: "licenca.pdf",
                rjesenje: "rjesenje.pdf",
                poreznoUvjerenje: "porezno.pdf");

            var rezultat = await _servis.ObradiZahtjevAsync(1, odobri: true);

            Assert.AreSame(zahtjev, rezultat);
            Assert.AreEqual("logo.png", firma.Slika);

            _storage.Verify(
                s => s.ObrisiPublic(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _storage.Verify(
                s => s.ObrisiPrivate(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        // White box: Branch Coverage.
        // Zahtjev ima dokumentaciju, ali nema povezan objekat firme.
        [TestMethod]
        public async Task ObradiZahtjevAsync_BezFirme_SpremaIVracaZahtjev()
        {
            var zahtjev = PostaviZahtjevNaCekanju(
                1,
                firma: null,
                rjesenje: "rjesenje.pdf",
                poreznoUvjerenje: "porezno.pdf");

            var rezultat = await _servis.ObradiZahtjevAsync(1, odobri: true);

            Assert.AreSame(zahtjev, rezultat);

            _repo.Verify(r => r.SacuvajAsync(), Times.Once);
        }

        // White box: Branch Coverage.
        // Odbijanje zahtjeva kada postoji povezana firma.
        [TestMethod]
        public async Task ObradiZahtjevAsync_Odbijen_FirmaNijeVerificirana()
        {
            var firma = new Firma();
            var zahtjev = PostaviZahtjevNaCekanju(1, firma);

            var rezultat = await _servis.ObradiZahtjevAsync(1, odobri: false);

            Assert.AreSame(zahtjev, rezultat);
            Assert.IsFalse(firma.AdminVerificirao);

            _repo.Verify(r => r.SacuvajAsync(), Times.Once);
        }

        // White box: Statement Coverage i Branch Coverage.
        // Odbijanje zahtjeva sa logotipom i licencom.
        [TestMethod]
        public async Task ObradiZahtjevAsync_Odbijen_BriseLogotipILicencu()
        {
            PostaviZahtjevNaCekanju(
                1,
                logotip: "logo.png",
                licenca: "licenca.pdf");

            await _servis.ObradiZahtjevAsync(1, odobri: false);

            _storage.Verify(
                s => s.ObrisiPublic("logo.png", It.IsAny<CancellationToken>()),
                Times.Once);

            _storage.Verify(
                s => s.ObrisiPrivate("licenca.pdf", It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // White box: Branch Coverage.
        // Odbijanje zahtjeva bez dokumenata.
        [TestMethod]
        public async Task ObradiZahtjevAsync_OdbijenBezDokumenata_NistaNeBrise()
        {
            var zahtjev = PostaviZahtjevNaCekanju(1);

            var rezultat = await _servis.ObradiZahtjevAsync(1, odobri: false);

            Assert.AreSame(zahtjev, rezultat);

            _storage.Verify(
                s => s.ObrisiPublic(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _storage.Verify(
                s => s.ObrisiPrivate(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        // White box: Condition Coverage.
        // Provjera nepotpune dokumentacije.
        // Provjerava se i dokument koji sadrzi samo razmake.
        [TestMethod]
        [DataRow("", "")]
        [DataRow("rjesenje.pdf", "")]
        [DataRow("", "porezno.pdf")]
        [DataRow(" ", "porezno.pdf")]
        public async Task ObradiZahtjevAsync_NepotpunaDokumentacija_VracaNull(
            string rjesenje,
            string porezno)
        {
            var firma = new Firma();

            var zahtjev = PostaviZahtjevNaCekanju(
                1,
                firma,
                rjesenje: rjesenje,
                poreznoUvjerenje: porezno);

            var rezultat = await _servis.ObradiZahtjevAsync(1, true);

            Assert.IsNull(rezultat);
            Assert.IsFalse(firma.AdminVerificirao);
            Assert.AreEqual(Status.NaCekanju, zahtjev.StatusVerifikacije);

            _repo.Verify(r => r.SacuvajAsync(), Times.Never);

            _storage.Verify(
                s => s.ObrisiPublic(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _storage.Verify(
                s => s.ObrisiPrivate(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        // White box: Branch Coverage.
        // Oba obavezna dokumenta su prilozena.
        [TestMethod]
        public async Task ObradiZahtjevAsync_PotpunaDokumentacija_OdobravaZahtjev()
        {
            var firma = new Firma();

            var zahtjev = PostaviZahtjevNaCekanju(
                1,
                firma,
                rjesenje: "rjesenje.pdf",
                poreznoUvjerenje: "porezno.pdf");

            var rezultat = await _servis.ObradiZahtjevAsync(1, true);

            Assert.AreSame(zahtjev, rezultat);
            Assert.IsTrue(firma.AdminVerificirao);

            _repo.Verify(r => r.SacuvajAsync(), Times.Once);
        }

        // White box: Statement Coverage i Branch Coverage.
        // Odbijanje zahtjeva kada su sva cetiri dokumenta prilozena.
        [TestMethod]
        public async Task ObradiZahtjevAsync_Odbijen_BriseSveDokumente()
        {
            var zahtjev = PostaviZahtjevNaCekanju(
                1,
                logotip: "logo.png",
                licenca: "licenca.pdf",
                rjesenje: "rjesenje.pdf",
                poreznoUvjerenje: "porezno.pdf");

            var rezultat = await _servis.ObradiZahtjevAsync(1, false);

            Assert.AreSame(zahtjev, rezultat);

            _storage.Verify(
                s => s.ObrisiPublic("logo.png", It.IsAny<CancellationToken>()),
                Times.Once);

            _storage.Verify(
                s => s.ObrisiPrivate("licenca.pdf", It.IsAny<CancellationToken>()),
                Times.Once);

            _storage.Verify(
                s => s.ObrisiPrivate("rjesenje.pdf", It.IsAny<CancellationToken>()),
                Times.Once);

            _storage.Verify(
                s => s.ObrisiPrivate("porezno.pdf", It.IsAny<CancellationToken>()),
                Times.Once);

            _repo.Verify(r => r.SacuvajAsync(), Times.Once);
        }

        // White box: Branch Coverage.
        // Odobravanje bez novog logotipa zadrzava postojecu sliku.
        [TestMethod]
        public async Task ObradiZahtjevAsync_BezLogotipa_ZadrzavaStaruSliku()
        {
            var firma = new Firma
            {
                Slika = "stara-slika.png"
            };

            PostaviZahtjevNaCekanju(
                1,
                firma,
                rjesenje: "rjesenje.pdf",
                poreznoUvjerenje: "porezno.pdf");

            var rezultat = await _servis.ObradiZahtjevAsync(1, true);

            Assert.IsNotNull(rezultat);
            Assert.AreEqual("stara-slika.png", firma.Slika);
        }

        // Izbor verzije za regresijsko testiranje.
        private Task<EmailVerifikacijaFirme?> PokreniVerziju(
            int verzija, int id, bool odobri)
        {
            return verzija switch
            {
                0 => _servis.ObradiZahtjevAsync0(id, odobri),
                1 => _servis.ObradiZahtjevAsync1(id, odobri),
                2 => _servis.ObradiZahtjevAsync2(id, odobri),
                3 => _servis.ObradiZahtjevAsync3(id, odobri),
                4 => _servis.ObradiZahtjevAsync(id, odobri),
                _ => throw new ArgumentException("Nepoznata verzija")
            };
        }

        // White box: Branch Coverage i Condition Coverage.
        // Slucaj kada zahtjev ne postoji i prvi uslov je tacan.
        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        public async Task SveVerzije_NepostojeciZahtjev_VracaNull(int verzija)
        {
            _repo.Setup(r => r.DajPoIdAsync(99))
                .ReturnsAsync((EmailVerifikacijaFirme?)null);

            var rezultat = await PokreniVerziju(verzija, 99, odobri: true);

            Assert.IsNull(rezultat);

            _repo.Verify(r => r.SacuvajAsync(), Times.Never);
        }

        // White box: Condition Coverage.
        // Zahtjev postoji, ali njegov status nije NaCekanju.
        [TestMethod]
        [DataRow(0, true)]
        [DataRow(1, true)]
        [DataRow(2, true)]
        [DataRow(3, true)]
        [DataRow(4, true)]
        public async Task SveVerzije_ZahtjevVecObradjen_VracaNullINeSprema(int verzija, bool prethodnaOdluka)
        {
            var zahtjev = PostaviZahtjevNaCekanju(1);
            zahtjev.ObradiVerifikaciju(prethodnaOdluka);

            var rezultat = await PokreniVerziju(verzija, 1, odobri: true);

            Assert.IsNull(rezultat);

            _repo.Verify(r => r.SacuvajAsync(), Times.Never);
        }

        // Regresija: Condition Coverage; Loop Coverage za V0.
        [TestMethod]
        [DataRow(0, "", "")]
        [DataRow(0, "rjesenje.pdf", "")]
        [DataRow(0, "", "porezno.pdf")]
        [DataRow(1, "", "")]
        [DataRow(1, "rjesenje.pdf", "")]
        [DataRow(1, "", "porezno.pdf")]
        [DataRow(2, "", "")]
        [DataRow(2, "rjesenje.pdf", "")]
        [DataRow(2, "", "porezno.pdf")]
        [DataRow(3, "", "")]
        [DataRow(3, "rjesenje.pdf", "")]
        [DataRow(3, "", "porezno.pdf")]
        [DataRow(4, "", "")]
        [DataRow(4, "rjesenje.pdf", "")]
        [DataRow(4, "", "porezno.pdf")]
        public async Task SveVerzije_NepotpunaDokumentacija_VracaNull(int verzija, string rjesenje,
            string porezno)
        {
            var firma = new Firma();

            var zahtjev = PostaviZahtjevNaCekanju(
                1,
                firma,
                rjesenje: rjesenje,
                poreznoUvjerenje: porezno);

            var rezultat = await PokreniVerziju(verzija, 1, true);

            Assert.IsNull(rezultat);
            Assert.IsFalse(firma.AdminVerificirao);
            Assert.AreEqual(Status.NaCekanju, zahtjev.StatusVerifikacije);

            _repo.Verify(r => r.SacuvajAsync(), Times.Never);

            _storage.Verify(
                s => s.ObrisiPublic(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _storage.Verify(
                s => s.ObrisiPrivate(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        // White box: Branch Coverage.
        // Oba obavezna dokumenta su prilozena.
        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        public async Task SveVerzije_PotpunaDokumentacija_OdobravaZahtjev(int verzija)
        {
            var firma = new Firma();

            var zahtjev = PostaviZahtjevNaCekanju(
                1,
                firma,
                rjesenje: "rjesenje.pdf",
                poreznoUvjerenje: "porezno.pdf");

            var rezultat = await PokreniVerziju(verzija, 1, true);

            Assert.AreSame(zahtjev, rezultat);
            Assert.IsTrue(firma.AdminVerificirao);

            _repo.Verify(r => r.SacuvajAsync(), Times.Once);
        }

        // White box: Statement Coverage i Branch Coverage.
        // Odbijanje zahtjeva kada su sva cetiri dokumenta prilozena.
        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        public async Task SveVerzije_Odbijen_BriseSveDokumente(int verzija)
        {
            var zahtjev = PostaviZahtjevNaCekanju(
                1,
                logotip: "logo.png",
                licenca: "licenca.pdf",
                rjesenje: "rjesenje.pdf",
                poreznoUvjerenje: "porezno.pdf");

            var rezultat = await PokreniVerziju(verzija, 1, false);

            Assert.AreSame(zahtjev, rezultat);

            _storage.Verify(
                s => s.ObrisiPublic("logo.png", It.IsAny<CancellationToken>()),
                Times.Once);

            _storage.Verify(
                s => s.ObrisiPrivate("licenca.pdf", It.IsAny<CancellationToken>()),
                Times.Once);

            _storage.Verify(
                s => s.ObrisiPrivate("rjesenje.pdf", It.IsAny<CancellationToken>()),
                Times.Once);

            _storage.Verify(
                s => s.ObrisiPrivate("porezno.pdf", It.IsAny<CancellationToken>()),
                Times.Once);

            _repo.Verify(r => r.SacuvajAsync(), Times.Once);
        }


        // Dodatni White Box testovi historijske verzije V0.
        [TestMethod]
        [DataRow(false, false)]
        [DataRow(true, false)]
        [DataRow(true, true)]
        public async Task V0_Odobrenje_FirmaILogotip(bool imaFirmu, bool imaLogo)
        {
            Firma? firma = imaFirmu ? new Firma { Slika = "stara.png" } : null;
            var zahtjev = PostaviZahtjevNaCekanju(1, firma,
                logotip: imaLogo ? "logo.png" : "",
                rjesenje: "rjesenje.pdf", poreznoUvjerenje: "porezno.pdf");

            var rezultat = await _servis.ObradiZahtjevAsync0(1, true);

            Assert.AreSame(zahtjev, rezultat);
            if (firma is not null)
            {
                Assert.IsTrue(firma.AdminVerificirao);
                Assert.AreEqual(imaLogo ? "logo.png" : "stara.png", firma.Slika);
                Assert.AreEqual("Amar", firma.Ime);
            }
            _repo.Verify(r => r.SacuvajAsync(), Times.Once);
            _storage.Verify(s => s.ObrisiPublic(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            _storage.Verify(s => s.ObrisiPrivate(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [TestMethod]
        [DataRow(" ", "porezno.pdf")]
        [DataRow("rjesenje.pdf", " ")]
        public async Task V0_DokumentSamoRazmaci_VracaNull(string rjesenje, string porezno)
        {
            var zahtjev = PostaviZahtjevNaCekanju(1, new Firma(),
                rjesenje: rjesenje, poreznoUvjerenje: porezno);
            var rezultat = await _servis.ObradiZahtjevAsync0(1, true);
            Assert.IsNull(rezultat);
            Assert.AreEqual(Status.NaCekanju, zahtjev.StatusVerifikacije);
            _repo.Verify(r => r.SacuvajAsync(), Times.Never);
        }

        [TestMethod]
        [DataRow(false, false, false, false, false)]
        [DataRow(true, false, false, false, false)]
        [DataRow(false, true, false, false, false)]
        [DataRow(false, false, true, false, false)]
        [DataRow(false, false, false, true, false)]
        [DataRow(false, false, false, false, true)]
        public async Task V0_Odbijanje_SelektivnoBrisanjeDokumenata(
            bool imaFirmu, bool logo, bool licenca, bool rjesenje, bool porezno)
        {
            Firma? firma = imaFirmu ? new Firma() : null;
            var zahtjev = PostaviZahtjevNaCekanju(1, firma,
                logotip: logo ? "logo.png" : "",
                licenca: licenca ? "licenca.pdf" : "",
                rjesenje: rjesenje ? "rjesenje.pdf" : "",
                poreznoUvjerenje: porezno ? "porezno.pdf" : "");
            var rezultat = await _servis.ObradiZahtjevAsync0(1, false);
            Assert.AreSame(zahtjev, rezultat);
            if (firma is not null)
                Assert.IsFalse(firma.AdminVerificirao);
            _repo.Verify(r => r.SacuvajAsync(), Times.Once);
            _storage.Verify(s => s.ObrisiPublic("logo.png", It.IsAny<CancellationToken>()), logo ? Times.Once() : Times.Never());
            _storage.Verify(s => s.ObrisiPrivate("licenca.pdf", It.IsAny<CancellationToken>()), licenca ? Times.Once() : Times.Never());
            _storage.Verify(s => s.ObrisiPrivate("rjesenje.pdf", It.IsAny<CancellationToken>()), rjesenje ? Times.Once() : Times.Never());
            _storage.Verify(s => s.ObrisiPrivate("porezno.pdf", It.IsAny<CancellationToken>()), porezno ? Times.Once() : Times.Never());
            _storage.Verify(s => s.ObrisiPublic(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Exactly(logo ? 1 : 0));
            _storage.Verify(s => s.ObrisiPrivate(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Exactly((licenca ? 1 : 0) + (rjesenje ? 1 : 0) + (porezno ? 1 : 0)));
        }

    }
}
