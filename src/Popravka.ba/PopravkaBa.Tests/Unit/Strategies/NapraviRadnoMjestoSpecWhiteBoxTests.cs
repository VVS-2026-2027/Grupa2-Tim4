using System.Linq.Expressions;
using System.Reflection;
using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Implementation;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Interface;
using PopravkaBa.Domain.Specifications.Subtype;

namespace PopravkaBa.Tests.Unit.Strategies
{
    // White box testovi za AdministratorStrategy.NapraviRadnoMjestoSpec (Ahmed Delić).
    // Testovi su u apstraktnoj klasi, a svaka verzija metode (V0, V1, ...) ima svoju izvedenu
    // klasu na dnu fajla, pa se isti testovi izvršavaju nad svim verzijama.
    // Brojevi čvorova odgovaraju komentarima "// čvor N" u verziji V0 i kontrolnom grafu.
    public abstract class NapraviRadnoMjestoSpecWhiteBoxTests
    {
        private const string TabPosao = "Oglasi za posao";

        protected AdministratorStrategy Strategija = null!;

        protected abstract ISpecification<OglasRadnoMjesto>? Pozovi(FilterPretrageDto filter);

        [TestInitialize]
        public void Setup() => Strategija = new AdministratorStrategy();

        // Oglas koji zadovoljava sve filtere iz testa TC-20; testovi mijenjaju samo ono što provjeravaju.
        private static OglasRadnoMjesto Oglas(int kategorija = 2, int mjesto = 5, string naslov = "Električar",
                                              string opis = "Rad na gradilištu", int minPrihod = 1000, int maxPrihod = 1500,
                                              int iskustvo = 3, VrstaZaposlenja vrsta = VrstaZaposlenja.PunoRadnoVrijeme,
                                              Status status = Status.Aktivan) => new()
        {
            Naslov = naslov,
            Opis = opis,
            MjestoID = mjesto,
            MinPrihod = minPrihod,
            MaxPrihod = maxPrihod,
            MinIskustvo = iskustvo,
            VrstaZaposlenja = vrsta,
            StatusOglasa = status,
            Kategorije = [new OglasKategorija { KategorijaID = kategorija }]
        };

        private static bool Zadovoljava(ISpecification<OglasRadnoMjesto> spec, OglasRadnoMjesto oglas)
            => spec.ToExpression().Compile()(oglas);

        // Čita listu ID-eva koju je metoda proslijedila specifikaciji (duplikat ne mijenja rezultat filtera,
        // pa se izbacivanje duplih ID-eva može provjeriti samo na samoj listi). Vraća null ako filter nije dodan.
        private static List<int>? ProcitajListu(ISpecification<OglasRadnoMjesto> spec, string nazivPolja)
        {
            var citac = new CitacPolja(nazivPolja);
            citac.Visit(spec.ToExpression());
            return citac.Lista;
        }

        private static List<int>? Kategorije(ISpecification<OglasRadnoMjesto> spec) => ProcitajListu(spec, "_kategorijaIds");
        private static List<int>? Lokacije(ISpecification<OglasRadnoMjesto> spec) => ProcitajListu(spec, "_mjestoIds");

        private sealed class CitacPolja(string nazivPolja) : ExpressionVisitor
        {
            public List<int>? Lista { get; private set; }

            protected override Expression VisitMember(MemberExpression node)
            {
                if (node.Member is FieldInfo polje && polje.Name == nazivPolja && node.Expression is ConstantExpression vlasnik)
                    Lista = (List<int>?)polje.GetValue(vlasnik.Value);
                return base.VisitMember(node);
            }
        }

        // ---------------- Pokrivenost puteva, iskaza i odluka ----------------

        // White box: pokrivenost puteva, iskaza i odluka (čvor 1 = TRUE)
        // Slučaj TC-01: aktivan je drugi tab -> metoda odmah vraća null, put 1-2-43
        [TestMethod]
        public void NapraviRadnoMjestoSpec_DrugiTab_VracaNull()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = "Izvrsioci usluga", KategorijaId = [1] });

            Assert.IsNull(spec);
        }

        // White box: pokrivenost puteva i odluka (sve odluke filtera FALSE); petlje s 0 prolaza;
        //            tok podataka: spec definisan u 16, korišten u 42 bez redefinicije
        // Slučaj TC-02: nema nijednog filtera -> prolaze svi aktivni oglasi
        [TestMethod]
        public void NapraviRadnoMjestoSpec_BezFiltera_PropustaSamoAktivneOglase()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao })!;

            Assert.IsNull(Kategorije(spec));
            Assert.IsNull(Lokacije(spec));
            Assert.IsTrue(Zadovoljava(spec, Oglas()));
            Assert.IsFalse(Zadovoljava(spec, Oglas(status: Status.Neaktivan)));
        }

        // White box: pokrivenost puteva i odluka (čvor 21 = TRUE)
        // Slučaj TC-11: ključna riječ se traži u naslovu ili u opisu
        [TestMethod]
        [DataRow("ELEKTRIČAR", true)]
        [DataRow("gradilištu", true)]
        [DataRow("vozač", false)]
        public void NapraviRadnoMjestoSpec_KljucnaRijec_TraziUNaslovuIOpisu(string rijec, bool ocekivano)
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, KljucneRijeci = rijec })!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Oglas()));
        }

        // White box: pokrivenost puteva i odluka (čvor 23 = FALSE, čvor 25 = TRUE, čvor 26 = FALSE)
        // Slučaj TC-12: zadano iskustvo 3 -> prolaze oglasi s iskustvom >= 3; granični slučaj 0 je pozitivan za int.IsPositive
        [TestMethod]
        [DataRow(3, 3, true)]
        [DataRow(3, 2, false)]
        [DataRow(0, 0, true)]
        [DataRow(0, -1, false)]
        public void NapraviRadnoMjestoSpec_GodineIskustva_FiltriraPoIskustvu(int godine, int iskustvoOglasa, bool ocekivano)
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, GodineIskustva = godine })!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Oglas(iskustvo: iskustvoOglasa)));
        }

        // White box: pokrivenost puteva i odluka (čvor 23 = FALSE, čvor 25 = FALSE)
        // Slučaj TC-13: negativno iskustvo -> filter iskustva se ne dodaje
        [TestMethod]
        public void NapraviRadnoMjestoSpec_NegativnoIskustvo_NeFiltriraPoIskustvu()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, GodineIskustva = -1 })!;

            Assert.IsTrue(Zadovoljava(spec, Oglas(iskustvo: -5)));
        }

        // White box: pokrivenost puteva i odluka (čvor 29 = TRUE)
        // Slučaj TC-14: zadan tip zaposlenja -> prolazi samo taj tip
        [TestMethod]
        public void NapraviRadnoMjestoSpec_TipZaposlenja_PropustaSamoTajTip()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, TipZaposlenja = VrstaZaposlenja.Praksa })!;

            Assert.IsTrue(Zadovoljava(spec, Oglas(vrsta: VrstaZaposlenja.Praksa)));
            Assert.IsFalse(Zadovoljava(spec, Oglas(vrsta: VrstaZaposlenja.Sezonski)));
        }

        // White box: pokrivenost puteva i odluka (čvor 40 = TRUE, čvor 41)
        // Slučaj TC-19: sortiranje nije zadano -> koristi se MinPrihod silazno
        [TestMethod]
        public void NapraviRadnoMjestoSpec_SortiranjeNull_SortiraPoMinPrihoduSilazno()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, SortiranjeRadnoMjesto = null })!;

            Assert.IsNull(spec.OrderBy);
            Assert.AreEqual(1000, (int)spec.OrderByDescending!.Compile()(Oglas(minPrihod: 1000, maxPrihod: 1500)));
        }

        // White box: pokrivenost odluka (čvor 40 = FALSE) za svaku vrijednost sortiranja
        // Slučaj TC-21: zadano sortiranje određuje polje (MinPrihod = 1000, MaxPrihod = 1500) i smjer
        [TestMethod]
        [DataRow(SortiranjeOglasaRadnoMjesto.MinPrihod_Asc, 1000, false)]
        [DataRow(SortiranjeOglasaRadnoMjesto.MinPrihod_Desc, 1000, true)]
        [DataRow(SortiranjeOglasaRadnoMjesto.MaxPrihod_Asc, 1500, false)]
        [DataRow(SortiranjeOglasaRadnoMjesto.MaxPrihod_Desc, 1500, true)]
        public void NapraviRadnoMjestoSpec_ZadanoSortiranje_KoristiIspravnoPoljeISmjer(
            SortiranjeOglasaRadnoMjesto sortiranje, int ocekivanoPolje, bool silazno)
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, SortiranjeRadnoMjesto = sortiranje })!;

            var koristeno = silazno ? spec.OrderByDescending : spec.OrderBy;
            var nekoristeno = silazno ? spec.OrderBy : spec.OrderByDescending;
            Assert.AreEqual(ocekivanoPolje, (int)koristeno!.Compile()(Oglas(minPrihod: 1000, maxPrihod: 1500)));
            Assert.IsNull(nekoristeno);
        }

        // White box: pokrivenost odluka (vrijednost enuma koja ne postoji; u V3 je to grana "nema u tabeli")
        // Slučaj TC-22: nepoznato sortiranje -> specifikacija bez sortiranja, bez izuzetka
        [TestMethod]
        public void NapraviRadnoMjestoSpec_NepoznatoSortiranje_VracaSpecBezSortiranja()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, SortiranjeRadnoMjesto = (SortiranjeOglasaRadnoMjesto)99 })!;

            Assert.IsNull(spec.OrderBy);
            Assert.IsNull(spec.OrderByDescending);
            Assert.IsTrue(Zadovoljava(spec, Oglas()));
        }

        // ---------------- Pokrivenost petlji i MC/DC za (id > 0 && !lista.Contains(id)) ----------------

        // White box: pokrivenost petlji (1 prolaz); MC/DC (id > 0, !Contains) = (T,T)
        // Slučaj TC-03: jedna validna kategorija
        [TestMethod]
        public void NapraviRadnoMjestoSpec_JednaKategorija_FiltriraPoKategoriji()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, KategorijaId = [2] })!;

            CollectionAssert.AreEqual(new List<int> { 2 }, Kategorije(spec));
            Assert.IsTrue(Zadovoljava(spec, Oglas(kategorija: 2)));
            Assert.IsFalse(Zadovoljava(spec, Oglas(kategorija: 1)));
        }

        // White box: MC/DC (F,-), uslov id > 0 sam mijenja ishod u odnosu na TC-03; čvor 17 = FALSE poslije prolaza petlje
        // Slučaj TC-04: nevalidna kategorija (0 i negativna) -> filter kategorije se ne dodaje
        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        public void NapraviRadnoMjestoSpec_NevalidnaKategorija_NeFiltriraPoKategoriji(int id)
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, KategorijaId = [id] })!;

            Assert.IsNull(Kategorije(spec));
            Assert.IsTrue(Zadovoljava(spec, Oglas(kategorija: 1)));
        }

        // White box: MC/DC (T,F), uslov !Contains sam mijenja ishod u odnosu na TC-03; petlja s 2 prolaza;
        //            tok podataka: kategorije definisane u 7, korištene u 6 (sljedeći prolaz)
        // Slučaj TC-05: ista kategorija dva puta -> ostaje jednom
        [TestMethod]
        public void NapraviRadnoMjestoSpec_DuplaKategorija_OstajeJednom()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, KategorijaId = [2, 2] })!;

            CollectionAssert.AreEqual(new List<int> { 2 }, Kategorije(spec));
        }

        // White box: pokrivenost petlji (2 prolaza, oba dodaju element)
        // Slučaj TC-06: dvije različite kategorije -> obje ostaju, istim redoslijedom
        [TestMethod]
        public void NapraviRadnoMjestoSpec_DvijeRazliciteKategorije_ObjeOstaju()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, KategorijaId = [2, 1] })!;

            CollectionAssert.AreEqual(new List<int> { 2, 1 }, Kategorije(spec));
            Assert.IsTrue(Zadovoljava(spec, Oglas(kategorija: 1)));
            Assert.IsFalse(Zadovoljava(spec, Oglas(kategorija: 3)));
        }

        // White box: pokrivenost petlji (1 prolaz, druga petlja); MC/DC (id > 0, !Contains) = (T,T)
        // Slučaj TC-07: jedna validna lokacija
        [TestMethod]
        public void NapraviRadnoMjestoSpec_JednaLokacija_FiltriraPoLokaciji()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, Lokacija = [5] })!;

            CollectionAssert.AreEqual(new List<int> { 5 }, Lokacije(spec));
            Assert.IsTrue(Zadovoljava(spec, Oglas(mjesto: 5)));
            Assert.IsFalse(Zadovoljava(spec, Oglas(mjesto: 6)));
        }

        // White box: MC/DC (F,-) za drugu petlju; čvor 19 = FALSE poslije prolaza petlje
        // Slučaj TC-08: nevalidna lokacija (0 i negativna) -> filter lokacije se ne dodaje
        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        public void NapraviRadnoMjestoSpec_NevalidnaLokacija_NeFiltriraPoLokaciji(int id)
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, Lokacija = [id] })!;

            Assert.IsNull(Lokacije(spec));
            Assert.IsTrue(Zadovoljava(spec, Oglas(mjesto: 6)));
        }

        // White box: MC/DC (T,F) za drugu petlju; petlja s 2 prolaza
        // Slučaj TC-09: ista lokacija dva puta -> ostaje jednom
        [TestMethod]
        public void NapraviRadnoMjestoSpec_DuplaLokacija_OstajeJednom()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, Lokacija = [5, 5] })!;

            CollectionAssert.AreEqual(new List<int> { 5 }, Lokacije(spec));
        }

        // White box: pokrivenost petlji (2 prolaza, oba dodaju element), druga petlja
        // Slučaj TC-10: dvije različite lokacije -> obje ostaju
        [TestMethod]
        public void NapraviRadnoMjestoSpec_DvijeRazliciteLokacije_ObjeOstaju()
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, Lokacija = [5, 6] })!;

            CollectionAssert.AreEqual(new List<int> { 5, 6 }, Lokacije(spec));
        }

        // White box: pokrivenost petlji (tipičan broj prolaza m = 7, miješani validni, dupli i nevalidni ID-evi)
        // Slučaj TC-23: [3, 0, 1, 3, -4, 2, 1] -> [3, 1, 2]
        [TestMethod]
        public void NapraviRadnoMjestoSpec_MijesaniIdevi_OstajuValidniIJedinstveni()
        {
            List<int> idevi = [3, 0, 1, 3, -4, 2, 1];

            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, KategorijaId = idevi, Lokacija = idevi })!;

            CollectionAssert.AreEqual(new List<int> { 3, 1, 2 }, Kategorije(spec));
            CollectionAssert.AreEqual(new List<int> { 3, 1, 2 }, Lokacije(spec));
        }

        // White box: pokrivenost petlji (veliki broj prolaza; lista nema gornju granicu pa ovo mijenja n-1, n, n+1)
        // Slučaj TC-24: 10 000 ID-eva od kojih je 500 različitih -> ostaje 500
        [TestMethod]
        public void NapraviRadnoMjestoSpec_DesetHiljadaIdeva_OstajePetstoRazlicitih()
        {
            var idevi = Enumerable.Range(0, 10_000).Select(i => i % 500 + 1).ToList();

            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, KategorijaId = idevi, Lokacija = idevi })!;

            CollectionAssert.AreEqual(Enumerable.Range(1, 500).ToList(), Kategorije(spec));
            CollectionAssert.AreEqual(Enumerable.Range(1, 500).ToList(), Lokacije(spec));
        }

        // ---------------- Pokrivenost uslova i MC/DC za granice plate ----------------

        // White box: pokrivenost uslova i MC/DC za (minPlata.HasValue && !maxPlata.HasValue) = (T,T)
        // Slučaj TC-15: samo donja granica 1000 -> poredi se s MaxPrihod oglasa (999 ne prolazi, 1000 prolazi)
        [TestMethod]
        [DataRow(1000, true)]
        [DataRow(999, false)]
        public void NapraviRadnoMjestoSpec_SamoMinPlata_PoredisaMaxPrihodom(int maxPrihod, bool ocekivano)
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, MinBudzet = 1000 })!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Oglas(minPrihod: 500, maxPrihod: maxPrihod)));
        }

        // White box: pokrivenost uslova i MC/DC za (!minPlata.HasValue && maxPlata.HasValue) = (T,T)
        // Slučaj TC-16: samo gornja granica 1000 -> poredi se s MinPrihod oglasa (1000 prolazi, 1001 ne)
        [TestMethod]
        [DataRow(1000, true)]
        [DataRow(1001, false)]
        public void NapraviRadnoMjestoSpec_SamoMaxPlata_PoredisaMinPrihodom(int minPrihod, bool ocekivano)
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, MaxBudzet = 1000 })!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Oglas(minPrihod: minPrihod, maxPrihod: 2000)));
        }

        // White box: pokrivenost uslova i MC/DC za (minPlata.HasValue && maxPlata.HasValue) = (T,T); čvor 14 = FALSE;
        //            tok podataka: minPlata i maxPlata definisane u 13, korištene u 39
        // Slučaj TC-17: raspon 1200-2000 -> prolaze oglasi čiji se raspon plate preklapa; 1200-1200 je granica za min > max
        [TestMethod]
        [DataRow(1200, 2000, 1000, 1500, true)]
        [DataRow(1200, 2000, 3000, 4000, false)]
        [DataRow(1200, 2000, 500, 1100, false)]
        [DataRow(1200, 1200, 1000, 1500, true)]
        public void NapraviRadnoMjestoSpec_ObjeGranicePlate_PropustaPreklapanje(int min, int max, int minPrihod, int maxPrihod, bool ocekivano)
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, MinBudzet = min, MaxBudzet = max })!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Oglas(minPrihod: minPrihod, maxPrihod: maxPrihod)));
        }

        // White box: pokrivenost puteva i odluka (čvor 14 = TRUE);
        //            tok podataka: minPlata i maxPlata redefinisane u 15, korištene u 39
        // Slučaj TC-18: min 2000 > max 1200 -> granice se zamijene, rezultat je isti kao za 1200-2000
        [TestMethod]
        [DataRow(1000, 1500, true)]
        [DataRow(3000, 4000, false)]
        [DataRow(500, 1100, false)]
        public void NapraviRadnoMjestoSpec_MinVeciOdMax_ZamijeniGranice(int minPrihod, int maxPrihod, bool ocekivano)
        {
            var spec = Pozovi(new FilterPretrageDto { AktivniTab = TabPosao, MinBudzet = 2000, MaxBudzet = 1200 })!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Oglas(minPrihod: minPrihod, maxPrihod: maxPrihod)));
        }

        // ---------------- Tok podataka: lanac redefinicija varijable spec ----------------

        // White box: tok podataka (spec: 16 -> 18 -> 20 -> 22 -> 28 -> 30 -> 39 -> 42); pokrivenost iskaza
        // Slučaj TC-20: svi filteri zajedno. Prvi red zadovoljava sve; svaki sljedeći krši tačno jedan filter,
        //               pa bi izgubljena redefinicija (neki filter "pregažen") oborila odgovarajući red.
        [TestMethod]
        [DataRow("nista", true)]
        [DataRow("status", false)]
        [DataRow("kategorija", false)]
        [DataRow("lokacija", false)]
        [DataRow("rijec", false)]
        [DataRow("iskustvo", false)]
        [DataRow("tip", false)]
        [DataRow("plata", false)]
        public void NapraviRadnoMjestoSpec_SviFilteri_SvakiFilterUticeNaRezultat(string prekrsen, bool ocekivano)
        {
            var filter = new FilterPretrageDto
            {
                AktivniTab = TabPosao,
                KategorijaId = [2],
                Lokacija = [5],
                KljucneRijeci = "električar",
                GodineIskustva = 3,
                TipZaposlenja = VrstaZaposlenja.PunoRadnoVrijeme,
                MinBudzet = 2000,
                MaxBudzet = 1200
            };
            var oglas = prekrsen switch
            {
                "status" => Oglas(status: Status.Neaktivan),
                "kategorija" => Oglas(kategorija: 1),
                "lokacija" => Oglas(mjesto: 6),
                "rijec" => Oglas(naslov: "Vozač"),
                "iskustvo" => Oglas(iskustvo: 2),
                "tip" => Oglas(vrsta: VrstaZaposlenja.Praksa),
                "plata" => Oglas(minPrihod: 100, maxPrihod: 200),
                _ => Oglas()
            };

            var spec = Pozovi(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, oglas));
        }
    }

    // ---------------- Verzije metode nad kojima se izvršavaju isti testovi ----------------

    [TestClass]
    public class NapraviRadnoMjestoSpec_V0_WhiteBoxTests : NapraviRadnoMjestoSpecWhiteBoxTests
    {
        protected override ISpecification<OglasRadnoMjesto>? Pozovi(FilterPretrageDto filter) => Strategija.NapraviRadnoMjestoSpec(filter);
    }

    [TestClass]
    public class NapraviRadnoMjestoSpec_V1_WhiteBoxTests : NapraviRadnoMjestoSpecWhiteBoxTests
    {
        protected override ISpecification<OglasRadnoMjesto>? Pozovi(FilterPretrageDto filter) => Strategija.NapraviRadnoMjestoSpec1(filter);
    }

    [TestClass]
    public class NapraviRadnoMjestoSpec_V2_WhiteBoxTests : NapraviRadnoMjestoSpecWhiteBoxTests
    {
        protected override ISpecification<OglasRadnoMjesto>? Pozovi(FilterPretrageDto filter) => Strategija.NapraviRadnoMjestoSpec2(filter);
    }

    [TestClass]
    public class NapraviRadnoMjestoSpec_V3_WhiteBoxTests : NapraviRadnoMjestoSpecWhiteBoxTests
    {
        protected override ISpecification<OglasRadnoMjesto>? Pozovi(FilterPretrageDto filter) => Strategija.NapraviRadnoMjestoSpec3(filter);
    }

    // V4 je refaktorisana verzija
    [TestClass]
    public class NapraviRadnoMjestoSpec_V4_WhiteBoxTests : NapraviRadnoMjestoSpecWhiteBoxTests
    {
        protected override ISpecification<OglasRadnoMjesto>? Pozovi(FilterPretrageDto filter) => Strategija.NapraviRadnoMjestoSpec4(filter);
    }
}
