using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Services.Implementation;
using PopravkaBa.Application.Strategies.Interface;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Interfaces;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Interface;
using PopravkaBa.Domain.Specifications.Subtype;
using PopravkaBa.Infrastructure.Wrappers;

namespace PopravkaBa.Tests.Unit.Services
{
    [TestClass]
    public class PretragaServiceTests
    {
        private Mock<IIzvrsilacUslugeRepository> _izvrsiociRepo = null!;
        private Mock<IOglasUslugeRepository> _uslugeRepo = null!;
        private Mock<IOglasRadnoMjestoRepository> _radnoMjestoRepo = null!;
        private Mock<IPretragaStrategy> _strategija = null!;
        private PretragaService _servis = null!;

        private static readonly string DugiOpis = new('a', 200);

        [TestInitialize]
        public void Postavi()
        {
            _izvrsiociRepo = new Mock<IIzvrsilacUslugeRepository>();
            _uslugeRepo = new Mock<IOglasUslugeRepository>();
            _radnoMjestoRepo = new Mock<IOglasRadnoMjestoRepository>();

            _strategija = new Mock<IPretragaStrategy>();
            _strategija.Setup(s => s.DajDefaultniTab()).Returns("Izvrsioci usluga");
            _strategija.Setup(s => s.DajDozvoljeneTabove()).Returns(["Izvrsioci usluga", "Oglasi za popravke"]);

            _servis = new PretragaService(_izvrsiociRepo.Object, _uslugeRepo.Object, _radnoMjestoRepo.Object);
        }

        private void PostaviIzvrsioce(params IzvrsilacUsluge[] izvrsioci)
        {
            _strategija.Setup(s => s.NapraviIzvrsilacUslugeSpec(It.IsAny<FilterPretrageDto>()))
                       .Returns(new AllSpecification<IzvrsilacUsluge>());
            _izvrsiociRepo.Setup(r => r.PronadjiAsync(It.IsAny<ISpecification<IzvrsilacUsluge>>(), It.IsAny<int>(), It.IsAny<int>()))
                          .ReturnsAsync(new StraniceniRezultat<IzvrsilacUsluge> { Stavke = [.. izvrsioci], Ukupno = 42 });
        }

        private void PostaviOglaseUsluga(params OglasUsluge[] oglasi)
        {
            _strategija.Setup(s => s.NapraviUslugeSpec(It.IsAny<FilterPretrageDto>()))
                       .Returns(new AktivanSpecification<OglasUsluge>());
            _uslugeRepo.Setup(r => r.PronadjiAsync(It.IsAny<ISpecification<OglasUsluge>>(), It.IsAny<int>(), It.IsAny<int>()))
                       .ReturnsAsync(new StraniceniRezultat<OglasUsluge> { Stavke = [.. oglasi], Ukupno = 7 });
        }

        private void PostaviOglaseRadnihMjesta(params OglasRadnoMjesto[] oglasi)
        {
            _strategija.Setup(s => s.NapraviRadnoMjestoSpec(It.IsAny<FilterPretrageDto>()))
                       .Returns(new AktivanSpecification<OglasRadnoMjesto>());
            _radnoMjestoRepo.Setup(r => r.PronadjiAsync(It.IsAny<ISpecification<OglasRadnoMjesto>>(), It.IsAny<int>(), It.IsAny<int>()))
                            .ReturnsAsync(new StraniceniRezultat<OglasRadnoMjesto> { Stavke = [.. oglasi], Ukupno = 3 });
        }

        private static Majstor KreirajMajstora(string? opis = "Kratak opis") => new()
        {
            Id = "majstor-1",
            UserName = "amar",
            Ime = "Amar",
            Prezime = "Hodžić",
            Slika = "slika.png",
            ProsjecnaOcjena = 4.5m,
            Opis = opis,
            MinCijenaUsluge = 30,
            BrojZavrsenihPoslova = 12,
            BrojRecenzija = 6,
            Mjesta = [new KorisnikMjesto { MjestoID = 1, Mjesto = new Mjesto { Naziv = "Sarajevo" } }],
            Kategorije = [new IzvrsilacKategorija { KategorijaID = 2, Kategorija = new Kategorija { Naziv = "Vodoinstalater" } }]
        };

        private static ApplicationUser KreirajVlasnika() => new() { Ime = "Lejla", Prezime = "Kovač", Slika = "vlasnik.png" };

        [TestMethod]
        public async Task PretraziAsync_AktivniTabNull_PostavljaDefaultniTabStrategije()
        {
            var filteri = new FilterPretrageDto { AktivniTab = null };

            var rezultat = await _servis.PretraziAsync(filteri, _strategija.Object);

            Assert.AreEqual("Izvrsioci usluga", filteri.AktivniTab);
            Assert.AreEqual("Izvrsioci usluga", rezultat.AktivniTab);
        }

        [TestMethod]
        public async Task PretraziAsync_AktivniTabZadan_NePitaStrategijuZaDefaultniTab()
        {
            var filteri = new FilterPretrageDto { AktivniTab = "Oglasi za popravke" };

            var rezultat = await _servis.PretraziAsync(filteri, _strategija.Object);

            Assert.AreEqual("Oglasi za popravke", rezultat.AktivniTab);
            _strategija.Verify(s => s.DajDefaultniTab(), Times.Never);
        }

        [TestMethod]
        public async Task PretraziAsync_BiloKojiFilter_VracaDozvoljeneTaboveStrategije()
        {
            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            CollectionAssert.AreEqual(new[] { "Izvrsioci usluga", "Oglasi za popravke" }, rezultat.DostupniTabovi.ToArray());
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(-3)]
        public async Task PretraziAsync_StranicaManjaOdJedan_KoristiPrvuStranicu(int stranica)
        {
            PostaviIzvrsioce();

            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto { Stranica = stranica }, _strategija.Object);

            Assert.AreEqual(1, rezultat.TrenutnaStrana);
            _izvrsiociRepo.Verify(r => r.PronadjiAsync(It.IsAny<ISpecification<IzvrsilacUsluge>>(), 1, 20), Times.Once);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(-5)]
        public async Task PretraziAsync_StavkiPoStraniciNijePozitivan_Koristi20(int stavki)
        {
            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto { StavkiPoStranici = stavki }, _strategija.Object);

            Assert.AreEqual(20, rezultat.StavkiPoStranici);
        }

        [TestMethod]
        public async Task PretraziAsync_ZadanaStranicaIVelicina_ProsljedjujeIhRepozitoriju()
        {
            PostaviIzvrsioce();

            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto { Stranica = 3, StavkiPoStranici = 10 }, _strategija.Object);

            Assert.AreEqual(3, rezultat.TrenutnaStrana);
            Assert.AreEqual(10, rezultat.StavkiPoStranici);
            _izvrsiociRepo.Verify(r => r.PronadjiAsync(It.IsAny<ISpecification<IzvrsilacUsluge>>(), 3, 10), Times.Once);
        }

        [TestMethod]
        public async Task PretraziAsync_StrategijaNemaSpecifikacija_NePozivaRepozitorije()
        {
            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            Assert.AreEqual(0, rezultat.UkupnoStavki);
            Assert.IsFalse(rezultat.Izvrsioci.Any());
            _izvrsiociRepo.Verify(r => r.PronadjiAsync(It.IsAny<ISpecification<IzvrsilacUsluge>>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _uslugeRepo.Verify(r => r.PronadjiAsync(It.IsAny<ISpecification<OglasUsluge>>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _radnoMjestoRepo.Verify(r => r.PronadjiAsync(It.IsAny<ISpecification<OglasRadnoMjesto>>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [TestMethod]
        public async Task PretraziAsync_SpecifikacijaIzvrsilaca_ProsljedjujeIstuSpecifikacijuRepozitoriju()
        {
            var spec = new AllSpecification<IzvrsilacUsluge>();
            _strategija.Setup(s => s.NapraviIzvrsilacUslugeSpec(It.IsAny<FilterPretrageDto>())).Returns(spec);
            _izvrsiociRepo.Setup(r => r.PronadjiAsync(spec, It.IsAny<int>(), It.IsAny<int>()))
                          .ReturnsAsync(new StraniceniRezultat<IzvrsilacUsluge>());

            await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            _izvrsiociRepo.Verify(r => r.PronadjiAsync(spec, 1, 20), Times.Once);
        }

        [TestMethod]
        public async Task PretraziAsync_PronadjeniIzvrsioci_MapiraPodatkeIzvrsioca()
        {
            PostaviIzvrsioce(KreirajMajstora());

            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            var izvrsilac = rezultat.Izvrsioci.Single();
            Assert.AreEqual(42, rezultat.UkupnoStavki);
            Assert.AreEqual("majstor-1", izvrsilac.Id);
            Assert.AreEqual("amar", izvrsilac.Username);
            Assert.AreEqual("Amar Hodžić", izvrsilac.DisplayName);
            Assert.AreEqual(4.5m, izvrsilac.ProsjecnaOcjena);
            Assert.AreEqual(30, izvrsilac.MinCijenaUsluge);
            Assert.AreEqual(12, izvrsilac.BrojZavrsenihPoslova);
            Assert.AreEqual(6, izvrsilac.BrojRecenzija);
            Assert.AreEqual("Sarajevo", izvrsilac.Lokacija);
            Assert.AreEqual("Vodoinstalater", izvrsilac.PrvaKategorija);
        }

        [TestMethod]
        public async Task PretraziAsync_OpisIzvrsiocaDuziOd150Znakova_SkracujeOpis()
        {
            PostaviIzvrsioce(KreirajMajstora(DugiOpis));

            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            var opis = rezultat.Izvrsioci.Single().Opis!;
            Assert.AreEqual(153, opis.Length);
            StringAssert.EndsWith(opis, "...");
        }

        [TestMethod]
        public async Task PretraziAsync_IzvrsilacBezOpisaMjestaIKategorija_VracaNullVrijednosti()
        {
            var majstor = KreirajMajstora(opis: null);
            majstor.Mjesta = null;
            majstor.Kategorije = null;
            PostaviIzvrsioce(majstor);

            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            var izvrsilac = rezultat.Izvrsioci.Single();
            Assert.IsNull(izvrsilac.Opis);
            Assert.IsNull(izvrsilac.Lokacija);
            Assert.IsNull(izvrsilac.PrvaKategorija);
        }

        [TestMethod]
        public async Task PretraziAsync_PronadjeniOglasiUsluga_MapiraPodatkeOglasa()
        {
            var datum = new DateTime(2026, 11, 1);
            PostaviOglaseUsluga(new OglasUsluge
            {
                OglasID = 5, Naslov = "Popravka bojlera", Opis = "Kratko", DatumObjave = datum,
                MinBudzet = 50, MaxBudzet = 150, VlasnikOglasa = KreirajVlasnika(),
                Mjesto = new Mjesto { Naziv = "Tuzla" }, Ponude = [new PonudaUsluge(), new PonudaUsluge()]
            });

            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            var oglas = rezultat.OglasiUsluga.Single();
            Assert.AreEqual(7, rezultat.UkupnoStavki);
            Assert.AreEqual(5, oglas.Id);
            Assert.AreEqual("Popravka bojlera", oglas.Naslov);
            Assert.AreEqual("Kratko", oglas.Opis);
            Assert.AreEqual(datum, oglas.DatumObjave);
            Assert.AreEqual(2, oglas.BrojPonuda);
            Assert.AreEqual(50, oglas.MinBudzet);
            Assert.AreEqual(150, oglas.MaxBudzet);
            Assert.AreEqual("Lejla K.", oglas.VlasnikSkracenoIme);
            Assert.AreEqual("vlasnik.png", oglas.VlasnikSlika);
            Assert.AreEqual("Tuzla", oglas.Lokacija);
        }

        [TestMethod]
        public async Task PretraziAsync_OglasUslugeDugogOpisaBezMjesta_SkracujeOpisILokacijaJeNull()
        {
            PostaviOglaseUsluga(new OglasUsluge { Naslov = "N", Opis = DugiOpis, VlasnikOglasa = KreirajVlasnika() });

            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            var oglas = rezultat.OglasiUsluga.Single();
            StringAssert.EndsWith(oglas.Opis!, "...");
            Assert.IsNull(oglas.Lokacija);
        }

        [TestMethod]
        public async Task PretraziAsync_PronadjeniOglasiRadnihMjesta_MapiraPodatkeOglasa()
        {
            PostaviOglaseRadnihMjesta(new OglasRadnoMjesto
            {
                OglasID = 9, Naslov = "Električar", Opis = DugiOpis, MinPrihod = 1000, MaxPrihod = 1500,
                VlasnikOglasa = KreirajVlasnika(), Mjesto = new Mjesto { Naziv = "Mostar" },
                Prijave = [new PrijavaRadnoMjesto()]
            });

            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            var oglas = rezultat.OglasiRadnihMjesta.Single();
            Assert.AreEqual(3, rezultat.UkupnoStavki);
            Assert.AreEqual(9, oglas.Id);
            Assert.AreEqual(1, oglas.BrojPrijava);
            Assert.AreEqual(1000, oglas.MinPrihod);
            Assert.AreEqual(1500, oglas.MaxPrihod);
            Assert.AreEqual("Lejla Kovač", oglas.VlasnikDisplayName);
            Assert.AreEqual("Mostar", oglas.Lokacija);
            StringAssert.EndsWith(oglas.Opis!, "...");
        }

        [TestMethod]
        public async Task PretraziAsync_OglasRadnogMjestaBezMjesta_LokacijaJeNull()
        {
            PostaviOglaseRadnihMjesta(new OglasRadnoMjesto { Naslov = "N", Opis = "Kratko", VlasnikOglasa = KreirajVlasnika() });

            var rezultat = await _servis.PretraziAsync(new FilterPretrageDto(), _strategija.Object);

            var oglas = rezultat.OglasiRadnihMjesta.Single();
            Assert.AreEqual("Kratko", oglas.Opis);
            Assert.IsNull(oglas.Lokacija);
        }
    }
}
