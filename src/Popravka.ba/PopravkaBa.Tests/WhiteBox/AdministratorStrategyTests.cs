using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Implementation;
using PopravkaBa.Application.Strategies.Interface;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Interface;
using PopravkaBa.Domain.Specifications.Subtype;

namespace PopravkaBa.Tests.WhiteBox
{
    [TestClass]
    public class AdministratorStrategyTests
    {
        private const string TabIzvrsioci = "Izvrsioci usluga";
        private AdministratorStrategy strategija = null!;

        [TestInitialize]
        public void Setup() => strategija = new AdministratorStrategy();
        private static bool Zadovoljava<T>(ISpecification<T> spec, T objekat)
            => spec.ToExpression().Compile()(objekat);
        //tab „Izvrsioci usluga“, KategorijaId = [1], Lokacija = [1], KljucneRijeci = "bojler", MinBudzet = 100, MaxBudzet = 300, FleksibilanBudzet = true, MinOcjena = 1, MaxOcjena = 5

        private static Majstor Izvrsilac(int kategorija = 1, int mjesto = 1, string? opis = "Popravka bojlera",
                                        string ime = "Amar", int? cijena = 200, decimal ocjena = 4m) => new()
                                        {
                                            Ime = ime,
                                            Prezime = "Hodžić",
                                            Opis = opis,
                                            MinCijenaUsluge = cijena,
                                            ProsjecnaOcjena = ocjena,
                                            Kategorije = [new IzvrsilacKategorija { KategorijaID = kategorija }],
                                            Mjesta = [new KorisnikMjesto { MjestoID = mjesto }]
                                        };

        private static FilterPretrageDto OsnovniFilter() => new()
        {
            AktivniTab = TabIzvrsioci,
            KategorijaId = [1],
            Lokacija = [1],
            KljucneRijeci = "bojler",
            MinBudzet = 100,
            MaxBudzet = 300,
            FleksibilanBudzet = true,
            MinOcjena = 1,
            MaxOcjena = 5
        };


        // White box: pokrivenost puteva, bazni put P1
        // Slučaj: svi filteri aktivni, tolerancija proširuje budžet 100–300 na 90–330
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta()
        {
            var spec = strategija.NapraviIzvrsilacUslugeSpec(OsnovniFilter())!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 90)));
            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 330)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 89)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 331)));
        }

        // White box: pokrivenost puteva, bazni put P2
        // Slučaj: aktivan je drugi tab, metoda vraća null
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_DrugiTab_VracaNull()
        {
            var filter = OsnovniFilter();
            filter.AktivniTab = "Oglasi za posao";

            Assert.IsNull(strategija.NapraviIzvrsilacUslugeSpec(filter));
        }

        // White box: pokrivenost puteva, bazni put P3
        // Slučaj: prazna lista kategorija, filter po kategoriji se ne primjenjuje
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_BezKategorija_PropustaSvakuKategoriju()
        {
            var filter = OsnovniFilter();
            filter.KategorijaId = [];

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(kategorija: 99)));
        }

        // White box: pokrivenost puteva, bazni put P4
        // Slučaj: prazna lista lokacija, filter po lokaciji se ne primjenjuje
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_BezLokacija_PropustaSvakuLokaciju()
        {
            var filter = OsnovniFilter();
            filter.Lokacija = [];

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(mjesto: 99)));
        }

        // White box: pokrivenost puteva, bazni put P5
        // Slučaj: ključne riječi su null pa se petlja preskače (grana 8 -> 16)
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_BezKljucnihRijeci_PropustaBiloKojiOpis()
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = null;

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: "Moleraj")));
        }

        // White box: pokrivenost puteva, bazni put P6; pokrivenost petlji (0 prolaza)
        // Slučaj: samo razmaci i petlja se ne izvrši jer nema ništs u split
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SamoRazmaci_NePrimjenjujeFilterRijeci()
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = "   ";

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: "Moleraj")));
        }

        // White box: pokrivenost puteva, bazni put P7; pokrivenost petlji (n+1 = 6 riječi)
        // Slučaj: prvih 5 riječi se prihvata, šesta pokreće break i ignoriše se
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SestRijeci_SestaSeIgnorise()
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = "popravka bojlera amar hodžić majstor nepostojeca";

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: "Popravka bojlera, majstor")));
        }

        // White box: pokrivenost puteva, bazni put P8
        // Slučaj: rijec od jednog slova se preskace u for petlji continueom
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_KratkaRijec_Preskace()
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = "a bojler";

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac()));
        }

        // White box: pokrivenost puteva, bazni put P9
        // Slučaj: ponovljena riječ preskače se preko continue
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_PonovljenaRijec_Preskace()
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = "bojler bojler";

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter);

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac()));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(opis: "Moleraj")));
        }

        // White box: pokrivenost puteva, bazni put P10
        // Slučaj: obrnut raspon budžeta (500–100), niko ne prolazi
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_ObrnutRasponBudzeta_NePropustaNikoga()
        {
            var filter = OsnovniFilter();
            filter.MinBudzet = 500;
            filter.MaxBudzet = 100;

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 100)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 300)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 500)));
        }

        // White box: pokrivenost puteva, bazni put P11
        // Slučaj: tolerancija isključena, budžet ostaje tačno 100–300
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_BezTolerancije_TacanBudzet()
        {
            var filter = OsnovniFilter();
            filter.FleksibilanBudzet = false;

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 100)));
            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 300)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 99)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 301)));
        }

        // White box: pokrivenost puteva, bazni put P12
        // Slučaj: samo gornja granica; uslov minBudzet < maxBudzet je false, pa nema tolerancije
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SamoMaxBudzet_GornjaGranicaBezTolerancije()
        {
            var filter = OsnovniFilter();
            filter.MinBudzet = null;

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 300)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 301)));
        }

        // White box: pokrivenost puteva, bazni put P13
        // Slučaj: samo donja granica, bez tolerancije
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SamoMinBudzet_DonjaGranicaBezTolerancije()
        {
            var filter = OsnovniFilter();
            filter.MaxBudzet = null;

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 100)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 99)));
        }

        // White box: pokrivenost puteva, bazni put P14
        // Slučaj: bez budžeta, filter po cijeni se ne primjenjuje
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_BezBudzeta_PropustaSvakuCijenu()
        {
            var filter = OsnovniFilter();
            filter.MinBudzet = null;
            filter.MaxBudzet = null;

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 5000)));
        }

        // White box: pokrivenost puteva, bazni put P15
        // Slučaj: bez najmanje ocjene, filter po ocjeni se ne primjenjuje
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_BezMinOcjene_PropustaIzvrsiocaBezRecenzija()
        {
            var filter = OsnovniFilter();
            filter.MinOcjena = null;

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(ocjena: 0m)));
        }

        // White box: pokrivenost puteva, bazni put P16
        // Slučaj: samo najmanja ocjena, filter po ocjeni se ne primjenjuje
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SamoMinOcjena_FilterOcjeneSeIgnorise()
        {
            var filter = OsnovniFilter();
            filter.MinOcjena = 2;
            filter.MaxOcjena = null;

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(ocjena: 1m)));
        }

        // White box: pokrivenost petlji (2, 3, 4 i n = 5 prolaza)
        // Slučaj: do 5 riječi sve se prihvataju i petlja završi kad ponestane riječi (bez break)
        [TestMethod]
        [DataRow("popravka bojlera")]                          
        [DataRow("popravka bojlera amar")]                     
        [DataRow("popravka bojlera amar hodžić")]              
        [DataRow("popravka bojlera amar hodžić majstor")]      
        public void NapraviIzvrsilacUslugeSpec_BrojRijeciDoGranice_PrihvataSveRijeci(string rijeci)
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = rijeci;

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: "Popravka bojlera, majstor")));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(opis: "Moleraj", ime: "Mirza")));
        }

        // White box: pokrivenost toka podataka (DU par: spec definisan kao AllSpecification -> upotreba u sortiranju)
        // Slučaj: postavljen je samo tab, nijedan filter ne redefiniše spec
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SamoTab_PropustaSvakogIzvrsioca()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci };

            var spec = strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(kategorija: 99, mjesto: 99, opis: "Moleraj", cijena: 5000, ocjena: 0m)));
        }

        /*
        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SortiranjeNull_KoristiZadanoSortiranje()
        {
            var filter = OsnovniFilter();
            filter.SortiranjeIzvrsilaca = null;

            var spec = (SortiranjeSpecification<IzvrsilacUsluge>)strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsNull(spec.OrderBy);
            Assert.IsNotNull(spec.OrderByDescending);
            Assert.AreEqual(4.5m, spec.OrderByDescending!.Compile()(Izvrsilac(ocjena: 4.5m)));
        }*/
    }
}