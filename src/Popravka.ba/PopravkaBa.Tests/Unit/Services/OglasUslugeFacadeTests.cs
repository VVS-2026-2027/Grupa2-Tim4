using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Services;
using PopravkaBa.Application.Services.Interface;
using PopravkaBa.Domain.Models;

namespace PopravkaBa.Tests.Unit.Services
{
    [TestClass]
    public class OglasUslugeFacadeTests
    {
        private Mock<IOglasUslugeService> _oglasService = null!;
        private Mock<IKategorijaService> _kategorijaService = null!;
        private OglasUslugeFacade _facade = null!;

        [TestInitialize]
        public void Postavi()
        {
            _oglasService = new Mock<IOglasUslugeService>();
            _kategorijaService = new Mock<IKategorijaService>();
            _facade = new OglasUslugeFacade(_oglasService.Object, _kategorijaService.Object);
        }

        [TestMethod]
        public async Task DajSveOglase_ServisImaOglase_VracaOglaseIzServisa()
        {
            var oglasi = new List<OglasUsluge> { new() };
            _oglasService.Setup(s => s.DajSveOglase()).ReturnsAsync(oglasi);

            var rezultat = await _facade.DajSveOglase();

            Assert.AreSame(oglasi, rezultat);
        }

        [TestMethod]
        public async Task DajOglasPoId_PostojeciId_VracaOglas()
        {
            var oglas = new OglasUsluge();
            _oglasService.Setup(s => s.DajOglasPoId(2)).ReturnsAsync(oglas);

            var rezultat = await _facade.DajOglasPoId(2);

            Assert.AreSame(oglas, rezultat);
        }

        [TestMethod]
        public async Task DajOglasPoId_NepostojeciId_VracaNull()
        {
            var rezultat = await _facade.DajOglasPoId(99);

            Assert.IsNull(rezultat);
        }

        [TestMethod]
        public async Task PronadjiOglase_PretragaBezLokacije_ProsljedjujeIhServisu()
        {
            var oglasi = new List<OglasUsluge>();
            _oglasService.Setup(s => s.PronadjiOglase("bojler", null)).ReturnsAsync(oglasi);

            var rezultat = await _facade.PronadjiOglase("bojler", null);

            Assert.AreSame(oglasi, rezultat);
        }

        [TestMethod]
        public async Task DajSveKategorije_ServisImaKategorije_VracaKategorije()
        {
            var kategorije = new List<Kategorija> { new() { Naziv = "Vodoinstalater" } };
            _kategorijaService.Setup(s => s.DajSveKategorije()).ReturnsAsync(kategorije);

            var rezultat = await _facade.DajSveKategorije();

            Assert.AreSame(kategorije, rezultat);
        }

        [TestMethod]
        public async Task ObjaviOglas_ValidanDto_VracaIdIDodajeKategorijeNovomOglasu()
        {
            var dto = new ObjaviOglasUslugeDto { KategorijeID = [4, 5] };
            _oglasService.Setup(s => s.ObjaviOglas(dto, "klijent-1")).ReturnsAsync(21);

            var id = await _facade.ObjaviOglas(dto, "klijent-1");

            Assert.AreEqual(21, id);
            _kategorijaService.Verify(s => s.DodajKategorijeOglasu(21, dto.KategorijeID), Times.Once);
        }

        [TestMethod]
        public async Task UrediOglas_ValidanDto_UredjujeOglasIAzuriraKategorije()
        {
            var dto = new UrediOglasUslugeDto { OglasID = 6, KategorijeID = [1] };

            await _facade.UrediOglas(dto);

            _oglasService.Verify(s => s.UrediOglas(dto), Times.Once);
            _kategorijaService.Verify(s => s.AzurirajKategorijeOglasa(6, dto.KategorijeID), Times.Once);
        }

        [TestMethod]
        public async Task ObrisiOglas_OglasId_PozivaServisINeBriseKategorije()
        {
            await _facade.ObrisiOglas(6);

            _oglasService.Verify(s => s.ObrisiOglas(6), Times.Once);
            _kategorijaService.Verify(s => s.UkloniSveKategorijeOglasa(It.IsAny<int>()), Times.Never);
        }

        [TestMethod]
        public async Task DajBrojZavrsenihAsync_ServisVracaBroj_VracaIstiBroj()
        {
            _oglasService.Setup(s => s.DajBrojZavrsenihAsync()).ReturnsAsync(37);

            var broj = await _facade.DajBrojZavrsenihAsync();

            Assert.AreEqual(37, broj);
        }
    }
}
