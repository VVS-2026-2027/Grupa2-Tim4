using PopravkaBa.Application.DTOs;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Subtype;

namespace PopravkaBa.Tests.Unit.Strategies
{
    // Dodatni zajednički testovi za strategije koje vide i oglase za posao (Administrator, Firma, Majstor).
    public abstract class PretragaStrategijaSaOglasimaZaPosaoTests : PretragaStrategijaZajednickiTests
    {
        protected override string[] OcekivaniTabovi => [TabIzvrsioci, TabUsluge, TabPosao];

        private static OglasRadnoMjesto Posao(int kategorija = 1, int mjesto = 1, string naslov = "Električar",
                                              string opis = "Rad na gradilištu", int minPrihod = 1000, int maxPrihod = 1500,
                                              int iskustvo = 2, VrstaZaposlenja vrsta = VrstaZaposlenja.PunoRadnoVrijeme,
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

        [TestMethod]
        [DataRow(TabIzvrsioci)]
        [DataRow(TabUsluge)]
        public void NapraviRadnoMjestoSpec_DrugiTab_VracaNull(string tab)
        {
            var spec = Strategija.NapraviRadnoMjestoSpec(new FilterPretrageDto { AktivniTab = tab });

            Assert.IsNull(spec);
        }

        [TestMethod]
        public void NapraviRadnoMjestoSpec_BezFiltera_PropustaSamoAktivneOglase()
        {
            var spec = Strategija.NapraviRadnoMjestoSpec(new FilterPretrageDto { AktivniTab = TabPosao })!;

            Assert.IsTrue(Zadovoljava(spec, Posao(status: Status.Aktivan)));
            Assert.IsFalse(Zadovoljava(spec, Posao(status: Status.Neaktivan)));
        }

        [TestMethod]
        public void NapraviRadnoMjestoSpec_BezSortiranja_SortiraPoMinimalnomPrihoduSilazno()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabPosao, SortiranjeRadnoMjesto = null };

            var spec = (SortiranjeSpecification<OglasRadnoMjesto>)Strategija.NapraviRadnoMjestoSpec(filter)!;

            Assert.IsNotNull(spec.OrderByDescending);
        }

        [TestMethod]
        public void NapraviRadnoMjestoSpec_FilterKategorijeILokacije_PropustaSamoOdgovarajuceOglase()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabPosao, KategorijaId = [2], Lokacija = [5] };

            var spec = Strategija.NapraviRadnoMjestoSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Posao(kategorija: 2, mjesto: 5)));
            Assert.IsFalse(Zadovoljava(spec, Posao(kategorija: 1, mjesto: 5)));
            Assert.IsFalse(Zadovoljava(spec, Posao(kategorija: 2, mjesto: 6)));
        }

        [TestMethod]
        [DataRow("ELEKTRIČAR", true)]
        [DataRow("gradilištu", true)]
        [DataRow("vozač", false)]
        public void NapraviRadnoMjestoSpec_KljucneRijeci_TraziUNaslovuIOpisu(string kljucnaRijec, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabPosao, KljucneRijeci = kljucnaRijec };

            var spec = Strategija.NapraviRadnoMjestoSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Posao()));
        }

        [TestMethod]
        [DataRow(5, true)]
        [DataRow(3, true)]
        [DataRow(2, false)]
        public void NapraviRadnoMjestoSpec_GodineIskustva_PropustaOglaseSaNajmanjeTolikoIskustva(int iskustvoOglasa, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabPosao, GodineIskustva = 3 };

            var spec = Strategija.NapraviRadnoMjestoSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Posao(iskustvo: iskustvoOglasa)));
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow(-2)]
        public void NapraviRadnoMjestoSpec_IskustvoNijeZadanoIliNegativno_NeFiltriraPoIskustvu(int? godine)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabPosao, GodineIskustva = godine };

            var spec = Strategija.NapraviRadnoMjestoSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Posao(iskustvo: -5)));
        }

        [TestMethod]
        public void NapraviRadnoMjestoSpec_TipZaposlenja_PropustaSamoTajTip()
        {
            var filter = new FilterPretrageDto { AktivniTab = TabPosao, TipZaposlenja = VrstaZaposlenja.Praksa };

            var spec = Strategija.NapraviRadnoMjestoSpec(filter)!;

            Assert.IsTrue(Zadovoljava(spec, Posao(vrsta: VrstaZaposlenja.Praksa)));
            Assert.IsFalse(Zadovoljava(spec, Posao(vrsta: VrstaZaposlenja.Sezonski)));
        }

        [TestMethod]
        [DataRow(1500, true)]
        [DataRow(900, false)]
        public void NapraviRadnoMjestoSpec_SamoMinimalniPrihod_PoredisaMaksimalnimPrihodomOglasa(int maxPrihod, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabPosao, MinBudzet = 1000 };

            var spec = Strategija.NapraviRadnoMjestoSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Posao(minPrihod: 500, maxPrihod: maxPrihod)));
        }

        [TestMethod]
        [DataRow(800, true)]
        [DataRow(1200, false)]
        public void NapraviRadnoMjestoSpec_SamoMaksimalniPrihod_PoredisaMinimalnimPrihodomOglasa(int minPrihod, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabPosao, MaxBudzet = 1000 };

            var spec = Strategija.NapraviRadnoMjestoSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Posao(minPrihod: minPrihod, maxPrihod: 2000)));
        }

        [TestMethod]
        [DataRow(1000, 1500, true)]
        [DataRow(3000, 4000, false)]
        public void NapraviRadnoMjestoSpec_ObjeGranicePrihoda_PropustaOglaseKojiSePreklapaju(int min, int max, bool ocekivano)
        {
            var filter = new FilterPretrageDto { AktivniTab = TabPosao, MinBudzet = 1200, MaxBudzet = 2000 };

            var spec = Strategija.NapraviRadnoMjestoSpec(filter)!;

            Assert.AreEqual(ocekivano, Zadovoljava(spec, Posao(minPrihod: min, maxPrihod: max)));
        }
    }
}
