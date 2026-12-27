using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Implementation;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Interface;

namespace PopravkaBa.Tests.WhiteBox
{

    [TestClass]
    public class NapraviUslugeSpecWhiteBoxTests
    {
        private List<OglasUsluge> oglasi = null!;

        private const string TabOglasi = "Oglasi za popravke";

        // Sve verzije metode: original (V0) i verzije iz code tuninga (V1–V3)
        // Svaki test se pomoću [DynamicData] izvršava nad svakom verzijom,
        // pa svaka verzija mora vratiti isti rezultat kao original (regresijski testovi)
        public static IEnumerable<object[]> Verzije
        {
            get
            {
                var s = new AdministratorStrategy();
                var verzije = new List<object[]>();
                verzije.Add(new object[] { "V0", new Func<FilterPretrageDto, ISpecification<OglasUsluge>?>(s.NapraviUslugeSpec) });
                verzije.Add(new object[] { "V1", new Func<FilterPretrageDto, ISpecification<OglasUsluge>?>(s.NapraviUslugeSpec1) });
                verzije.Add(new object[] { "V2", new Func<FilterPretrageDto, ISpecification<OglasUsluge>?>(s.NapraviUslugeSpec2) });
                verzije.Add(new object[] { "V3", new Func<FilterPretrageDto, ISpecification<OglasUsluge>?>(s.NapraviUslugeSpec3) });
                verzije.Add(new object[] { "V4", new Func<FilterPretrageDto, ISpecification<OglasUsluge>?>(s.NapraviUslugeSpec4) });
                return verzije;
            }
        }

        [TestInitialize]
        public void Setup()
        {
            // Fiksni testni podaci (ID, naslov, opis, mjesto, kategorije, budžet od-do, status)
            oglasi = new List<OglasUsluge>
            {
                Oglas(1, "Popravka slavine", "Curi slavina u kupatilu", 1, new[] { 1 }, 50, 100),
                Oglas(2, "Krecenje stana", "Potrebno okreciti dvije sobe", 2, new[] { 2 }, 200, 400),
                Oglas(3, "Zamjena bojlera", "Bojler u kupatilu ne grije", 1, new[] { 1, 3 }, 300, 600),
                Oglas(4, "Popravka slavine", "Stari oglas", 1, new[] { 1 }, 50, 100, Status.Neaktivan),
                Oglas(5, "Postavljanje plocica", "Plocice u kupatilu i kuhinji, cijev za vodu", 3, new[] { 4 }, 700, 1000),
                Oglas(6, "Kompletna adaptacija", "slavina cijev bojler kupatilo plocice", 2, new[] { 1 }, 1000, 3000),
            };
        }

        // Pomoćne metode

        private static OglasUsluge Oglas(int id, string naslov, string opis, int mjesto, int[] kategorije,
                                         int minBudzet, int maxBudzet, Status status = Status.Aktivan)
        {
            return new OglasUsluge
            {
                OglasID = id,
                Naslov = naslov,
                Opis = opis,
                MjestoID = mjesto,
                Kategorije = kategorije.Select(k => new OglasKategorija { OglasID = id, KategorijaID = k }).ToList(),
                MinBudzet = minBudzet,
                MaxBudzet = maxBudzet,
                StatusOglasa = status
            };
        }

        private static FilterPretrageDto Filter() => new FilterPretrageDto { AktivniTab = TabOglasi };

        private List<int> Primijeni(ISpecification<OglasUsluge>? spec)
        {
            Assert.IsNotNull(spec);
            IEnumerable<OglasUsluge> rezultat = oglasi.Where(spec!.ToExpression().Compile());

            if (spec.OrderByDescending != null)
                rezultat = rezultat.OrderByDescending(spec.OrderByDescending.Compile());
            else if (spec.OrderBy != null)
                rezultat = rezultat.OrderBy(spec.OrderBy.Compile());

            return rezultat.Select(o => o.OglasID).ToList();
        }

        /// ID-evi oglasa koji prolaze filter, poredani po ID-u, kao tekst (npr. "1, 6").
        /// Poredani su po ID-u jer filter testovi provjeravaju kojii oglasi prolaze, a ne redoslijed
        /// (redoslijed određuje sortiranje, koje posebno provjerava TC-14).
        private string IdeviOglasa(Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda, FilterPretrageDto filter)
        {
            var idevi = Primijeni(metoda(filter)).OrderBy(id => id);
            return string.Join(", ", idevi);
        }

        private string RedoslijedOglasa(Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda, FilterPretrageDto filter)
        {
            return string.Join(", ", Primijeni(metoda(filter)));
        }


        // TC-01 White box: pokrivenost puteva (bazni put P1);
        // Slučaj: ispravan tab, bez ikakvih filtera -> svi aktivni oglasi (oglas 4 je neaktivan)
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_BezFiltera_VracaSveAktivneOglase(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            Assert.AreEqual("1, 2, 3, 5, 6", IdeviOglasa(metoda, Filter()), verzija);
        }

        // TC-02 White box: pokrivenost iskaza (return null) + odluka 1 = DA 
        // Slučaj: pogrešan tab -> metoda vraća null
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_DrugiTab_VracaNull(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.AktivniTab = "Oglasi za posao";

            Assert.IsNull(metoda(filter), verzija);
        }

        // TC-03  White box: pokrivenost odluka (odluka 3 = DA), iskaz u čvoru 4
        // Slučaj: filter po kategoriji 3 -> samo oglas 3
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_FilterKategorije_VracaSamoOglaseIzKategorije(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KategorijaId = new List<int> { 3 };

            Assert.AreEqual("3", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-04 White box: pokrivenost odluka (odluka 5 = DA), iskaz u čvoru 6
        // Slučaj: filter po lokaciji 3 -> samo oglas 5
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_FilterLokacije_VracaSamoOglaseSaLokacije(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.Lokacija = new List<int> { 3 };

            Assert.AreEqual("5", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-05 White box: pokrivenost odluka (odluka 7 = DA, odluka 9 = NE odmah) + pokrivenost petlji (0 prolaza)
        // Slučaj: ključne riječi su samo razmaci -> nisu prazan string, ali split daje 0 riječi -> nema filtera
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_KljucneRijeciSamoRazmaci_PetljaSeNeIzvrsava(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KljucneRijeci = "   ";

            Assert.AreEqual("1, 2, 3, 5, 6", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-06 White box: pokrivenost uslova + MC/DC za (rijec.Length < 2 || !iskoristene.Add(rijec))
        // Slučaj: jedna prekratka riječ "a" -> preskače se -> nema filtera
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_PrekratkaRijec_PreskaceSe(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KljucneRijeci = "a";

            Assert.AreEqual("1, 2, 3, 5, 6", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-07 White box: MC/DC za (rijec.Length < 2 || !iskoristene.Add(rijec)): oba uslova FALSE -> riječ se koristi            
        // Slučaj: "slavina" -> oglasi kojima naslov ili opis sadrži "slavina" (1 i 6; oglas 4 je neaktivan)
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_JednaKljucnaRijec_VracaOglaseSaRijecju(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KljucneRijeci = "slavina";

            Assert.AreEqual("1, 6", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-08 White box: MC/DC za (rijec.Length < 2 || !iskoristene.Add(rijec))
        // Slučaj: "slavina Slavina" -> druga riječ je duplikat (bez obzira na velika slova) -> isto kao jedna riječ
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_DuplikatRijeci_PreskaceSe(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KljucneRijeci = "slavina Slavina";

            Assert.AreEqual("1, 6", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-09  White box: pokrivenost odluka (odluka 12 = DA, break) + pokrivenost petlji (n = 5 riječi)
        // Slučaj: 5 različitih riječi -> sve moraju biti u oglasu -> samo oglas 6
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_PetRijeci_PetljaSePrekidaNaMaksimumu(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KljucneRijeci = "slavina cijev bojler kupatilo plocice";

            Assert.AreEqual("6", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-10 White box: MC/DC za (minBudzet.HasValue && !maxBudzet.HasValue) = (T,T)
        // Slučaj: samo MinBudzet = 250 -> oglasi čiji je MaxBudzet >= 250 (2, 3, 5, 6)
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_SamoMinBudzet_VracaOglaseSaMaxBudzetomIznad(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.MinBudzet = 250;

            Assert.AreEqual("2, 3, 5, 6", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-11 White box: MC/DC za (!minBudzet.HasValue && maxBudzet.HasValue) = (T,T)
        // Slučaj: samo MaxBudzet = 150 -> oglasi čiji je MinBudzet <= 150 (1)
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_SamoMaxBudzet_VracaOglaseSaMinBudzetomIspod(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.MaxBudzet = 150;

            Assert.AreEqual("1", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-12 White box: MC/DC za (minBudzet.HasValue && !maxBudzet.HasValue) = (T,F) i (minBudzet.HasValue && maxBudzet.HasValue) = (T,T)
        // Slučaj: budžet 250–500 -> oglasi čiji se opseg budžeta preklapa s 250–500 (2 i 3)
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_ObjeGraniceBudzeta_VracaOglaseUOpsegu(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.MinBudzet = 250;
            filter.MaxBudzet = 500;

            Assert.AreEqual("2, 3", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-13 White box: pokrivenost odluka (odluka 13 = DA), iskaz zamjene u čvoru 14
        // Slučaj: MinBudzet = 500 > MaxBudzet = 250 -> granice se zamijene -> isti rezultat kao za 250–500
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_MinVeciOdMax_GraniceSeZamijene(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.MinBudzet = 500;
            filter.MaxBudzet = 250;

            Assert.AreEqual("2, 3", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-14 White box: pokrivenost odluka za operator ?? (odluka 24 = NE), iskaz u čvoru 25
        // Slučaj: SortiranjeUsluge = null -> koristi se podrazumijevano MinBudzet_Desc,
        //         pa je redoslijed isti kao kad se MinBudzet_Desc zada eksplicitno
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_SortiranjeNull_KoristiPodrazumijevanoSortiranje(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var bezSortiranja = Filter();
            bezSortiranja.SortiranjeUsluge = null;

            var eksplicitno = Filter();
            eksplicitno.SortiranjeUsluge = SortiranjeOglasaUsluge.MinBudzet_Desc;

            Assert.AreEqual(RedoslijedOglasa(metoda, eksplicitno), RedoslijedOglasa(metoda, bezSortiranja), verzija);
        }

        // TC-15 White box: pokrivenost petlji – m prolaza (tipičan broj, m = 3 < n)
        // Slučaj: 3 riječi -> sve tri ima samo oglas 6 (oglas 5 ima "cijev", ali "kupatilu", ne "kupatilo")
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_TriRijeci_SveMorajuBitiUOglasu(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KljucneRijeci = "slavina cijev kupatilo";

            Assert.AreEqual("6", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-16 White box: pokrivenost petlji – n−1 prolaza (4 riječi, break se još ne izvršava)
        // Slučaj: 4 riječi -> samo oglas 6
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_CetiriRijeci_PetljaZavrsavaBezBreaka(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KljucneRijeci = "slavina cijev bojler kupatilo";

            Assert.AreEqual("6", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-17 White box: pokrivenost petlji – n+1 (6 riječi): šesta riječ se ignoriše zbog break-a
        // Slučaj: 6. riječ "krecenje" nije u oglasu 6; da se nije ignorisala, rezultat bi bio prazan
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_SestRijeci_SestaRijecSeIgnorise(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KljucneRijeci = "slavina cijev bojler kupatilo plocice krecenje";

            Assert.AreEqual("6", IdeviOglasa(metoda, filter), verzija);
        }

        // TC-18 White box: pokrivenost petlji – više od n prolaza bez break-a (preskočene riječi se ne broje);
        // Slučaj: 6 prekratkih riječi + "slavina" = 7 prolaza, ali samo 1 iskorištena riječ -> oglasi 1 i 6
        [TestMethod]
        [DynamicData(nameof(Verzije))]
        public void NapraviUslugeSpec_ViseOdPetProlazaSaPreskocenimRijecima_NemaPrekida(string verzija, Func<FilterPretrageDto, ISpecification<OglasUsluge>?> metoda)
        {
            var filter = Filter();
            filter.KljucneRijeci = "a b c d e f slavina";

            Assert.AreEqual("1, 6", IdeviOglasa(metoda, filter), verzija);
        }
    }
}