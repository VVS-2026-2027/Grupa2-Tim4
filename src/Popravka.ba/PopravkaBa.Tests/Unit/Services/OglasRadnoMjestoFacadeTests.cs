using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Services;
using PopravkaBa.Application.Services.Interface;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;

namespace PopravkaBa.Tests.Unit.Services
{
    [TestClass]
    public class OglasRadnoMjestoFacadeTests
    {
        private Mock<IOglasRadnoMjestoService> _oglasService = null!;
        private Mock<IKategorijaService> _kategorijaService = null!;
        private Mock<IUvjetOglasaService> _uvjetiService = null!;
        private Mock<IVozackeDozvoleService> _dozvoleService = null!;
        private OglasRadnoMjestoFacade _facade = null!;

        [TestInitialize]
        public void Postavi()
        {
            _oglasService = new Mock<IOglasRadnoMjestoService>();
            _kategorijaService = new Mock<IKategorijaService>();
            _uvjetiService = new Mock<IUvjetOglasaService>();
            _dozvoleService = new Mock<IVozackeDozvoleService>();
            _facade = new OglasRadnoMjestoFacade(_oglasService.Object, _kategorijaService.Object,
                                                 _uvjetiService.Object, _dozvoleService.Object);
        }

        [TestMethod]
        public async Task DajSveOglase_ServisImaOglase_VracaOglaseIzServisa()
        {
            var oglasi = new List<OglasRadnoMjesto> { new() };
            _oglasService.Setup(s => s.DajSveOglase()).ReturnsAsync(oglasi);

            var rezultat = await _facade.DajSveOglase();

            Assert.AreSame(oglasi, rezultat);
        }

        [TestMethod]
        public async Task DajOglasPoId_PostojeciId_VracaOglas()
        {
            var oglas = new OglasRadnoMjesto();
            _oglasService.Setup(s => s.DajOglasPoId(4)).ReturnsAsync(oglas);

            var rezultat = await _facade.DajOglasPoId(4);

            Assert.AreSame(oglas, rezultat);
        }

        [TestMethod]
        public async Task DajOglasPoId_NepostojeciId_VracaNull()
        {
            var rezultat = await _facade.DajOglasPoId(99);

            Assert.IsNull(rezultat);
        }

        [TestMethod]
        public async Task PronadjiOglase_PretragaILokacija_ProsljedjujeIhServisu()
        {
            var oglasi = new List<OglasRadnoMjesto>();
            _oglasService.Setup(s => s.PronadjiOglase("električar", 3)).ReturnsAsync(oglasi);

            var rezultat = await _facade.PronadjiOglase("električar", 3);

            Assert.AreSame(oglasi, rezultat);
        }

        [TestMethod]
        public async Task DajSveKategorije_ServisImaKategorije_VracaKategorije()
        {
            var kategorije = new List<Kategorija> { new() { Naziv = "Elektro" } };
            _kategorijaService.Setup(s => s.DajSveKategorije()).ReturnsAsync(kategorije);

            var rezultat = await _facade.DajSveKategorije();

            Assert.AreSame(kategorije, rezultat);
        }

        [TestMethod]
        public async Task DajSveUvjeteOglasa_OglasId_VracaUvjeteIzServisa()
        {
            var uvjeti = new List<UvjetOglasa?> { new() };
            _uvjetiService.Setup(s => s.DajSveUvjeteOglasa(4)).ReturnsAsync(uvjeti);

            var rezultat = await _facade.DajSveUvjeteOglasa(4);

            Assert.AreSame(uvjeti, rezultat);
        }

        [TestMethod]
        public async Task ObjaviOglas_ValidanDto_VracaIdNovogOglasa()
        {
            var dto = new ObjaviOglasRadnoMjestoDto { KategorijeID = [1], Uvjeti = ["Iskustvo"] };
            _oglasService.Setup(s => s.ObjaviOglas(dto, "vlasnik-1")).ReturnsAsync(15);

            var id = await _facade.ObjaviOglas(dto, "vlasnik-1");

            Assert.AreEqual(15, id);
        }

        [TestMethod]
        public async Task ObjaviOglas_ValidanDto_DodajeKategorijeUvjeteIDozvoleNovomOglasu()
        {
            var dto = new ObjaviOglasRadnoMjestoDto
            {
                KategorijeID = [1, 2],
                Uvjeti = ["Vozačka dozvola"],
                VozackeDozvole = [VozackaDozvola.B]
            };
            _oglasService.Setup(s => s.ObjaviOglas(dto, "vlasnik-1")).ReturnsAsync(15);

            await _facade.ObjaviOglas(dto, "vlasnik-1");

            _kategorijaService.Verify(s => s.DodajKategorijeOglasu(15, dto.KategorijeID), Times.Once);
            _uvjetiService.Verify(s => s.DodajUvjeteOglasu(15, dto.Uvjeti), Times.Once);
            _dozvoleService.Verify(s => s.DodajVozackeDozvoleOglasu(15, dto.VozackeDozvole), Times.Once);
        }

        [TestMethod]
        public async Task UrediOglas_ValidanDto_UredjujeOglasIAzuriraPovezanePodatke()
        {
            var dto = new UrediOglasRadnoMjestoDto
            {
                OglasID = 8,
                KategorijeID = [3],
                Uvjeti = ["Iskustvo"],
                VozackeDozvole = [VozackaDozvola.C]
            };

            await _facade.UrediOglas(dto);

            _oglasService.Verify(s => s.UrediOglas(dto), Times.Once);
            _kategorijaService.Verify(s => s.AzurirajKategorijeOglasa(8, dto.KategorijeID), Times.Once);
            _uvjetiService.Verify(s => s.AzurirajUvjeteOglasa(8, dto.Uvjeti), Times.Once);
            _dozvoleService.Verify(s => s.AzurirajVozackeDozvoleOglasa(8, dto.VozackeDozvole), Times.Once);
        }

        [TestMethod]
        public async Task ObrisiOglas_OglasId_PozivaSamoServisOglasa()
        {
            await _facade.ObrisiOglas(8);

            _oglasService.Verify(s => s.ObrisiOglas(8), Times.Once);
            _kategorijaService.Verify(s => s.UkloniSveKategorijeOglasa(It.IsAny<int>()), Times.Never);
            _uvjetiService.Verify(s => s.UkloniSveUvjeteOglasa(It.IsAny<int>()), Times.Never);
        }
    }
}
