using Microsoft.AspNetCore.Mvc;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Tests.Helpers;
using PopravkaBa.Web.Controllers;
using PopravkaBa.Web.Models.ViewModels;

namespace PopravkaBa.Tests.Unit.Controllers
{
    [TestClass]
    public class DetaljiWhiteBoxTests
    {
        protected virtual Task<IActionResult> Pozovi(OglasUslugeController c) => c.Detalji(1);

        private async Task<OglasUslugeDetaljiViewModel> Model(Scenarij s)
        {
            var rezultat = await Pozovi(s.Kontroler());
            return (OglasUslugeDetaljiViewModel)((ViewResult)rezultat).Model!;
        }

        // White box: iskazi, odluke, bazni put B1. Slučaj: oglas ne postoji -> NotFound
        [TestMethod]
        public async Task Detalji_NemaOglasa_VracaNotFound()
        {
            var rezultat = await Pozovi(new Scenarij().Kontroler());
            Assert.IsInstanceOfType(rezultat, typeof(NotFoundResult));
        }

        // White box: odluke, bazni put B2. Slučaj: Ponude i Kategorije su null
        [TestMethod]
        public async Task Detalji_PonudeIKategorijeNull_VracaPrazneListe()
        {
            var oglas = Scenarij.NapraviOglas(0);
            oglas.Ponude = null;
            oglas.Kategorije = null;
            var vm = await Model(new Scenarij { Oglas = oglas });
            Assert.AreEqual(0, vm.Ponude.Count);
            Assert.IsNull(vm.ProsjecnaCijenaPonude);
        }

        // White box: petlje (0, 1, 2, m, veliki broj prolaza), tok podataka (prosjek definisan pa korišten)
        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(5)]
        [DataRow(1000)]
        public async Task Detalji_BrojPonuda_SveSuMapiraneSaRazlikom(int n)
        {
            var vm = await Model(new Scenarij { Oglas = Scenarij.NapraviOglas(n) });
            Assert.AreEqual(n, vm.Ponude.Count);
            Assert.IsTrue(vm.Ponude.All(p => p.RazlikaOdProsjeka == 20m));
        }

        // White box: odluke i uslovi za (prosjek postoji, cijena postoji): (F,T) i (T,F), tok podataka
        [TestMethod]
        [DataRow(false, true)]
        [DataRow(true, false)]
        public async Task Detalji_BezProsjekaIliCijene_RazlikaJeNull(bool imaProsjek, bool imaCijenu)
        {
            var s = new Scenarij
            {
                Oglas = Scenarij.NapraviOglas(1, imaCijenu ? 120 : null),
                Prosjek = imaProsjek ? 100m : null
            };
            var vm = await Model(s);
            Assert.IsNull(vm.Ponude[0].RazlikaOdProsjeka);
        }

        // White box: MC/DC za (vlasnik || admin): (T,-), (F,T), (F,F)
        [TestMethod]
        [DataRow("vlasnik", "Klijent", true)]
        [DataRow("drugi", "Administrator", true)]
        [DataRow("drugi", "Klijent", false)]
        public async Task Detalji_Vlasnistvo_PostavljaJeVlasnik(string id, string uloga, bool ocekivano)
        {
            var s = new Scenarij { Oglas = Scenarij.NapraviOglas(0), KorisnikId = id, Uloge = new[] { uloga } };
            Assert.AreEqual(ocekivano, (await Model(s)).JeVlasnik);
        }

        // White box: MC/DC za (Majstor || Firma) && nijeVlasnik
        [TestMethod]
        [DataRow("drugi", "Majstor", true)]
        [DataRow("drugi", "Firma", true)]
        [DataRow("drugi", "Klijent", false)]
        [DataRow("vlasnik", "Majstor", false)]
        public async Task Detalji_Uloga_PostavljaMozeApplicirati(string id, string uloga, bool ocekivano)
        {
            var s = new Scenarij { Oglas = Scenarij.NapraviOglas(0), KorisnikId = id, Uloge = new[] { uloga } };
            Assert.AreEqual(ocekivano, (await Model(s)).MozeApplicirati);
        }

        // White box: uslovi u Any(). Slučaj: korisnik ima / nema ponudu na oglasu
        [TestMethod]
        [DataRow("m1", true)]
        [DataRow("drugi", false)]
        public async Task Detalji_PostojecaPonuda_PostavljaVecApplicirao(string id, bool ocekivano)
        {
            var s = new Scenarij { Oglas = Scenarij.NapraviOglas(1), KorisnikId = id };
            Assert.AreEqual(ocekivano, (await Model(s)).VecApplicirao);
        }

        // White box: MC/DC za (JeVlasnik && Isporuceno && id != null), uslovi u lambdi,
        // odluka izvrsenaPonuda != null, bazni putevi
        [TestMethod]
        [DataRow("vlasnik", null, Status.Isporuceno, Status.Isporuceno, false, true)]  // (T,T,T)
        [DataRow("vlasnik", null, Status.Isporuceno, Status.Prihvaceno, false, true)]  // drugi uslov lambde
        [DataRow("vlasnik", null, Status.Isporuceno, Status.Isporuceno, true, false)]  // može ocijeniti
        [DataRow("vlasnik", null, Status.Isporuceno, Status.NaCekanju, false, false)]  // nema izvršene ponude
        [DataRow("drugi", null, Status.Isporuceno, Status.Isporuceno, false, false)]   // (F,-,-)
        [DataRow("vlasnik", null, Status.Aktivan, Status.Isporuceno, false, false)]    // (T,F,-)
        [DataRow(null, "Administrator", Status.Isporuceno, Status.Isporuceno, false, false)] // (T,T,F)
        public async Task Detalji_ZavrsenPosao_PostavljaVecOcijenjen(string? id, string? uloga,
            Status statusOglasa, Status statusPonude, bool mozeRecenziju, bool ocekivano)
        {
            var s = new Scenarij
            {
                Oglas = Scenarij.NapraviOglas(1, 120, statusOglasa, statusPonude),
                KorisnikId = id,
                Uloge = uloga == null ? Array.Empty<string>() : new[] { uloga },
                MozeRecenziju = mozeRecenziju
            };
            Assert.AreEqual(ocekivano, (await Model(s)).VecOcijenjen);
        }
    }

    // Isti testovi nad verzijom 1
    [TestClass]
    public class DetaljiV1Tests : DetaljiWhiteBoxTests
    {
        protected override Task<IActionResult> Pozovi(OglasUslugeController c) => c.Detalji1(1);
    }

    // Isti testovi nad verzijom 2
    [TestClass]
    public class DetaljiV2Tests : DetaljiWhiteBoxTests
    {
        protected override Task<IActionResult> Pozovi(OglasUslugeController c) => c.Detalji2(1);
    }

    // Isti testovi nad verzijom 3
    [TestClass]
    public class DetaljiV3Tests : DetaljiWhiteBoxTests
    {
        protected override Task<IActionResult> Pozovi(OglasUslugeController c) => c.Detalji3(1);
    }

    // Isti testovi nad verzijom 4
    [TestClass]
    public class DetaljiV4Tests : DetaljiWhiteBoxTests
    {
        protected override Task<IActionResult> Pozovi(OglasUslugeController c) => c.Detalji4(1);
    }
}
