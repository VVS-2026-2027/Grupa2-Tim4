using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Implementation;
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

        // Verzije metode nad kojima se pokreću svi testovi (V0 = original, V1–V3 = code tuning)
        private static readonly string[] SveVerzije = ["V0", "V1", "V2", "V3"];   // kasnije: ["V0", "V1", "V2", "V3"]

        public static IEnumerable<object[]> Verzije
            => SveVerzije.Select(v => new object[] { v });

        private static readonly string[] RijeciDoGranice =
        [
            "popravka bojlera",                       // 2 prolaza
            "popravka bojlera amar",                  // m = 3 prolaza
            "popravka bojlera amar hodžić",           // n-1 = 4 prolaza
            "popravka bojlera amar hodžić majstor"    // n = 5 prolaza
        ];

        public static IEnumerable<object[]> VerzijeIRijeci
            => from v in SveVerzije
               from r in RijeciDoGranice
               select new object[] { v, r };

        [TestInitialize]
        public void Setup() => strategija = new AdministratorStrategy();

        private ISpecification<IzvrsilacUsluge>? Napravi(string verzija, FilterPretrageDto filter) => verzija switch
        {
            "V0" => strategija.NapraviIzvrsilacUslugeSpec(filter),
            "V1" => strategija.NapraviIzvrsilacUslugeSpec1(filter),
            "V2" => strategija.NapraviIzvrsilacUslugeSpec2(filter),
            "V3" => strategija.NapraviIzvrsilacUslugeSpec3(filter),
            _ => throw new ArgumentException($"Nepoznata verzija: {verzija}")
        };

        private static bool Zadovoljava<T>(ISpecification<T> spec, T objekat)
            => spec.ToExpression().Compile()(objekat);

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

        // Ulaz za bazni put P1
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
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta(string verzija)
        {
            var spec = Napravi(verzija, OsnovniFilter())!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 90)), verzija);
            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 330)), verzija);
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 89)), verzija);
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 331)), verzija);
        }

        // White box: pokrivenost puteva, bazni put P2
        // Slučaj: aktivan je drugi tab, metoda vraća null
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_DrugiTab_VracaNull(string verzija)
        {
            var filter = OsnovniFilter();
            filter.AktivniTab = "Oglasi za posao";

            Assert.IsNull(Napravi(verzija, filter), verzija);
        }

        // White box: pokrivenost puteva, bazni put P3
        // Slučaj: prazna lista kategorija, filter po kategoriji se ne primjenjuje
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_BezKategorija_PropustaSvakuKategoriju(string verzija)
        {
            var filter = OsnovniFilter();
            filter.KategorijaId = [];

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(kategorija: 99)), verzija);
        }

        // White box: pokrivenost puteva, bazni put P4
        // Slučaj: prazna lista lokacija, filter po lokaciji se ne primjenjuje
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_BezLokacija_PropustaSvakuLokaciju(string verzija)
        {
            var filter = OsnovniFilter();
            filter.Lokacija = [];

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(mjesto: 99)), verzija);
        }

        // White box: pokrivenost puteva, bazni put P5
        // Slučaj: ključne riječi su null pa se petlja preskače (grana 8 -> 16)
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_BezKljucnihRijeci_PropustaBiloKojiOpis(string verzija)
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = null;

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: "Moleraj")), verzija);
        }

        // White box: pokrivenost puteva, bazni put P6; pokrivenost petlji (0 prolaza)
        // Slučaj: samo razmaci, Split ne daje nijednu riječ pa se petlja ne izvrši
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_SamoRazmaci_NePrimjenjujeFilterRijeci(string verzija)
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = "   ";

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: "Moleraj")), verzija);
        }

        // White box: pokrivenost puteva, bazni put P7; pokrivenost petlji (n+1 = 6 riječi)
        // Slučaj: prvih 5 riječi se prihvata, šesta pokreće break i ignoriše se
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_SestRijeci_SestaSeIgnorise(string verzija)
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = "popravka bojlera amar hodžić majstor nepostojeca";

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: "Popravka bojlera, majstor")), verzija);
        }

        // White box: pokrivenost puteva, bazni put P8
        // Slučaj: riječ od jednog slova ("q") preskače se preko continue
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_KratkaRijec_Preskace(string verzija)
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = "q bojler";

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac()), verzija);
        }

        // White box: pokrivenost puteva, bazni put P9
        // Slučaj: ponovljena riječ preskače se preko continue
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_PonovljenaRijec_Preskace(string verzija)
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = "bojler bojler";

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac()), verzija);
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(opis: "Moleraj")), verzija);
        }

        // White box: pokrivenost puteva, bazni put P10
        // Slučaj: obrnut raspon budžeta (500–100), niko ne prolazi
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_ObrnutRasponBudzeta_NePropustaNikoga(string verzija)
        {
            var filter = OsnovniFilter();
            filter.MinBudzet = 500;
            filter.MaxBudzet = 100;

            var spec = Napravi(verzija, filter)!;

            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 100)), verzija);
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 300)), verzija);
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 500)), verzija);
        }

        // White box: pokrivenost puteva, bazni put P11
        // Slučaj: tolerancija isključena, budžet ostaje tačno 100–300
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_BezTolerancije_TacanBudzet(string verzija)
        {
            var filter = OsnovniFilter();
            filter.FleksibilanBudzet = false;

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 100)), verzija);
            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 300)), verzija);
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 99)), verzija);
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 301)), verzija);
        }

        // White box: pokrivenost puteva, bazni put P12
        // Slučaj: samo gornja granica; uslov minBudzet < maxBudzet je false, pa nema tolerancije
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_SamoMaxBudzet_GornjaGranicaBezTolerancije(string verzija)
        {
            var filter = OsnovniFilter();
            filter.MinBudzet = null;

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 300)), verzija);
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 301)), verzija);
        }

        // White box: pokrivenost puteva, bazni put P13
        // Slučaj: samo donja granica, bez tolerancije
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_SamoMinBudzet_DonjaGranicaBezTolerancije(string verzija)
        {
            var filter = OsnovniFilter();
            filter.MaxBudzet = null;

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 100)), verzija);
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: 99)), verzija);
        }

        // White box: pokrivenost puteva, bazni put P14
        // Slučaj: bez budžeta, filter po cijeni se ne primjenjuje
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_BezBudzeta_PropustaSvakuCijenu(string verzija)
        {
            var filter = OsnovniFilter();
            filter.MinBudzet = null;
            filter.MaxBudzet = null;

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 5000)), verzija);
        }

        // White box: pokrivenost puteva, bazni put P15
        // Slučaj: bez najmanje ocjene, filter po ocjeni se ne primjenjuje
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_BezMinOcjene_PropustaIzvrsiocaBezRecenzija(string verzija)
        {
            var filter = OsnovniFilter();
            filter.MinOcjena = null;

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(ocjena: 0m)), verzija);
        }

        // White box: pokrivenost puteva, bazni put P16
        // Slučaj: samo najmanja ocjena, filter po ocjeni se ne primjenjuje
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_SamoMinOcjena_FilterOcjeneSeIgnorise(string verzija)
        {
            var filter = OsnovniFilter();
            filter.MinOcjena = 2;
            filter.MaxOcjena = null;

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(ocjena: 1m)), verzija);
        }

        // White box: pokrivenost petlji (2, 3, 4 i n = 5 prolaza)
        // Slučaj: do 5 riječi sve se prihvataju i petlja završi kad ponestane riječi (bez break)
        [TestMethod]
        [DynamicData(nameof(VerzijeIRijeci))]
        public void NapraviIzvrsilacUslugeSpec_BrojRijeciDoGranice_PrihvataSveRijeci(string verzija, string rijeci)
        {
            var filter = OsnovniFilter();
            filter.KljucneRijeci = rijeci;

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: "Popravka bojlera, majstor")), $"{verzija}: {rijeci}");
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(opis: "Moleraj", ime: "Mirza")), $"{verzija}: {rijeci}");
        }

        // White box: pokrivenost toka podataka (DU par: spec definisan kao AllSpecification -> upotreba u sortiranju)
        // Slučaj: postavljen je samo tab, nijedan filter ne redefiniše spec
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_SamoTab_PropustaSvakogIzvrsioca(string verzija)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci };

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(kategorija: 99, mjesto: 99, opis: "Moleraj", cijena: 5000, ocjena: 0m)), verzija);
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

        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviIzvrsilacUslugeSpec_NestandardniBrojevi_VracaRezultate(string verzija)
        {
            var filter = OsnovniFilter();
            filter.MinBudzet = 94;
            filter.MaxBudzet = 116;

            var spec = Napravi(verzija, filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: 105)), verzija);
        }
    }
}