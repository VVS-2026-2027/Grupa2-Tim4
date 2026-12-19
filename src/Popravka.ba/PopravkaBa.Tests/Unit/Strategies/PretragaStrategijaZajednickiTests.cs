using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Interface;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Interface;
using PopravkaBa.Domain.Specifications.Subtype;

namespace PopravkaBa.Tests.Unit.Strategies
{
    // Zajednički testovi za sve strategije pretrage (Administrator, Firma, Majstor, Klijent).
    // Konkretne testne klase nasljeđuju ove testove i zadaju samo strategiju, ulogu i tabove.
    public abstract class PretragaStrategijaZajednickiTests
    {
        protected const string TabIzvrsioci = "Izvrsioci usluga";
        protected const string TabUsluge = "Oglasi za popravke";
        protected const string TabPosao = "Oglasi za posao";

        protected IPretragaStrategy Strategija = null!;

        protected abstract IPretragaStrategy KreirajStrategiju();
        protected abstract KorisnickeUloge OcekivanaUloga { get; }
        protected abstract string[] OcekivaniTabovi { get; }

        [TestInitialize]
        public void PostaviStrategiju() => Strategija = KreirajStrategiju();

        protected static bool Zadovoljava<T>(ISpecification<T> spec, T objekat) => spec.ToExpression().Compile()(objekat);

        protected static Majstor Izvrsilac(int kategorija = 1, int mjesto = 1, string? opis = "Popravka bojlera",
                                           string ime = "Amar", int? cijena = 50, decimal ocjena = 4m) => new()
        {
            Ime = ime,
            Prezime = "Hodžić",
            Opis = opis,
            MinCijenaUsluge = cijena,
            ProsjecnaOcjena = ocjena,
            Kategorije = [new IzvrsilacKategorija { KategorijaID = kategorija }],
            Mjesta = [new KorisnikMjesto { MjestoID = mjesto }]
        };

        protected static OglasUsluge Usluga(int kategorija = 1, int mjesto = 1, string naslov = "Popravka bojlera",
                                            string opis = "Bojler curi", int min = 50, int max = 150,
                                            Status status = Status.Aktivan) => new()
        {
            Naslov = naslov,
            Opis = opis,
            MjestoID = mjesto,
            MinBudzet = min,
            MaxBudzet = max,
            StatusOglasa = status,
            Kategorije = [new OglasKategorija { KategorijaID = kategorija }]
        };

        // ---------------- Osnovni podaci strategije ----------------

        [TestMethod]
        public void DajUlogu_Poziv_VracaUloguStrategije()
        {
            Assert.AreEqual(OcekivanaUloga, Strategija.DajUlogu());
        }

        [TestMethod]
        public void DajDozvoljeneTabove_Poziv_VracaTaboveZaUlogu()
        {
            CollectionAssert.AreEqual(OcekivaniTabovi, Strategija.DajDozvoljeneTabove().ToArray());
        }

        [TestMethod]
        public void DajDefaultniTab_Poziv_VracaTabIzvrsilaca()
        {
            Assert.AreEqual(TabIzvrsioci, Strategija.DajDefaultniTab());
        }

        // ---------------- Pretraga izvršilaca ----------------

        [TestMethod]
        [DataRow(TabUsluge)]
        [DataRow(TabPosao)]
        [DataRow(null)]
        public void NapraviIzvrsilacUslugeSpec_DrugiTab_VracaNull(string? tab)
        {
            var spec = Strategija.NapraviIzvrsilacUslugeSpec(new FilterPretrageDto { AktivniTab = tab });

            Assert.IsNull(spec);
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_BezFiltera_PropustaSvakogIzvrsioca()
        {
            var spec = Strategija.NapraviIzvrsilacUslugeSpec(new FilterPretrageDto { AktivniTab = TabIzvrsioci })!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(cijena: null, opis: null)));
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_BezSortiranja_SortiraPoOcjeniSilazno()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, SortiranjeIzvrsilaca = null };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter) as SortiranjeSpecification<IzvrsilacUsluge>;

            Assert.IsNotNull(spec);
            Assert.IsNotNull(spec.OrderByDescending);
            Assert.IsNull(spec.OrderBy);
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SortiranjePoCijeniRastuce_KoristiRastuceSortiranje()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, SortiranjeIzvrsilaca = SortiranjeIzvrsilacaUsluga.MinCijena_Asc };

            var spec = (SortiranjeSpecification<IzvrsilacUsluge>)Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsNotNull(spec.OrderBy);
            Assert.IsNull(spec.OrderByDescending);
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_FilterKategorije_PropustaSamoIzvrsioceIzKategorije()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, KategorijaId = [1] };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(kategorija: 1)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(kategorija: 2)));
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_FilterLokacije_PropustaSamoIzvrsioceIzMjesta()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, Lokacija = [7] };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(mjesto: 7)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(mjesto: 8)));
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_KljucnaRijecUOpisu_PropustaIzvrsioca()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, KljucneRijeci = "BOJLER" };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: "Popravka bojlera")));
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_KljucnaRijecUImenu_PropustaIzvrsioca()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, KljucneRijeci = "amar" };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(opis: null, ime: "Amar")));
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_KljucnaRijecNigdjeNePostoji_OdbijaIzvrsioca()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, KljucneRijeci = "električar" };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(opis: "Popravka bojlera", ime: "Amar")));
        }

        [TestMethod]
        [DataRow(60, true)]
        [DataRow(50, true)]
        [DataRow(40, false)]
        public void NapraviIzvrsilacUslugeSpec_SamoMinimalnaCijena_PropustaSkupljeIliJednake(int cijena, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, MinBudzet = 50 };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Izvrsilac(cijena: cijena)));
        }

        [TestMethod]
        [DataRow(40, true)]
        [DataRow(60, false)]
        public void NapraviIzvrsilacUslugeSpec_SamoMaksimalnaCijena_PropustaJeftinije(int cijena, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, MaxBudzet = 50 };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Izvrsilac(cijena: cijena)));
        }

        [TestMethod]
        [DataRow(40, true)]
        [DataRow(20, false)]
        [DataRow(70, false)]
        public void NapraviIzvrsilacUslugeSpec_ObjeGraniceCijene_PropustaCijenuUOpsegu(int cijena, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, MinBudzet = 30, MaxBudzet = 50 };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Izvrsilac(cijena: cijena)));
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_IzvrsilacBezCijeneIMinimalnaCijena_OdbijaIzvrsioca()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, MinBudzet = 10 };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(cijena: null)));
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_OpsegOcjene_PropustaSamoOcjeneUOpsegu()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, MinOcjena = 3.5m, MaxOcjena = 5m };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(ocjena: 4m)));
            Assert.IsFalse(Zadovoljava(spec, Izvrsilac(ocjena: 3m)));
        }

        [TestMethod]
        public void NapraviIzvrsilacUslugeSpec_SamoMinimalnaOcjena_NeFiltriraPoOcjeni()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabIzvrsioci, MinOcjena = 4m };

            var spec = Strategija.NapraviIzvrsilacUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Izvrsilac(ocjena: 1m)));
        }

        // ---------------- Pretraga oglasa za usluge ----------------

        [TestMethod]
        [DataRow(TabIzvrsioci)]
        [DataRow(TabPosao)]
        public void NapraviUslugeSpec_DrugiTab_VracaNull(string tab)
        {
            var spec = Strategija.NapraviUslugeSpec(new FilterPretrageDto { AktivniTab = tab });

            Assert.IsNull(spec);
        }

        [TestMethod]
        public void NapraviUslugeSpec_BezFiltera_PropustaSamoAktivneOglase()
        {
            var spec = Strategija.NapraviUslugeSpec(new FilterPretrageDto { AktivniTab = TabUsluge })!;

            Assert.IsTrue(Zadovoljava(spec, Usluga(status: Status.Aktivan)));
            Assert.IsFalse(Zadovoljava(spec, Usluga(status: Status.Neaktivan)));
        }

        [TestMethod]
        public void NapraviUslugeSpec_BezSortiranja_SortiraPoMinimalnomBudzetuSilazno()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabUsluge, SortiranjeUsluge = null };

            var spec = (SortiranjeSpecification<OglasUsluge>)Strategija.NapraviUslugeSpec(filter)!;

            Assert.IsNotNull(spec.OrderByDescending);
        }

        [TestMethod]
        public void NapraviUslugeSpec_FilterKategorijeILokacije_PropustaSamoOdgovarajuceOglase()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabUsluge, KategorijaId = [1], Lokacija = [3] };

            var spec = Strategija.NapraviUslugeSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Usluga(kategorija: 1, mjesto: 3)));
            Assert.IsFalse(Zadovoljava(spec, Usluga(kategorija: 2, mjesto: 3)));
            Assert.IsFalse(Zadovoljava(spec, Usluga(kategorija: 1, mjesto: 4)));
        }

        [TestMethod]
        [DataRow("bojler", true)]
        [DataRow("curi", true)]
        [DataRow("klima", false)]
        public void NapraviUslugeSpec_KljucneRijeci_TraziUNaslovuIOpisu(string kljucnaRijec, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabUsluge, KljucneRijeci = kljucnaRijec };

            var spec = Strategija.NapraviUslugeSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Usluga(naslov: "Popravka bojlera", opis: "Bojler curi")));
        }

        [TestMethod]
        [DataRow(150, true)]
        [DataRow(80, false)]
        public void NapraviUslugeSpec_SamoMinimalniBudzet_PoredisaMaksimalnimBudzetomOglasa(int maxOglasa, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabUsluge, MinBudzet = 100 };

            var spec = Strategija.NapraviUslugeSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Usluga(min: 50, max: maxOglasa)));
        }

        [TestMethod]
        [DataRow(50, true)]
        [DataRow(120, false)]
        public void NapraviUslugeSpec_SamoMaksimalniBudzet_PoredisaMinimalnimBudzetomOglasa(int minOglasa, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabUsluge, MaxBudzet = 100 };

            var spec = Strategija.NapraviUslugeSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Usluga(min: minOglasa, max: 200)));
        }

        [TestMethod]
        [DataRow(50, 150, true)]
        [DataRow(300, 400, false)]
        public void NapraviUslugeSpec_ObjeGraniceBudzeta_PropustaOglaseKojiSePreklapaju(int min, int max, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabUsluge, MinBudzet = 100, MaxBudzet = 200 };

            var spec = Strategija.NapraviUslugeSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Usluga(min: min, max: max)));
        }
    }
}
