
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

        // White box: Condition Coverage i Loop Coverage.
        // Petlja ima dvije iteracije, sa 0 ili 1 prilozenim dokumentom.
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

        // White box: Loop Coverage i Branch Coverage.
        // Obje iteracije povecavaju brojac i procenat iznosi 100%.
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
    }
}
