using PopravkaBa.Application.Strategies.Implementation;
using PopravkaBa.Application.Strategies.Interface;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;

namespace PopravkaBa.Tests.Unit.Strategies
{
    [TestClass]
    public class StatistikaStrategijeTests
    {
        // Inline podaci: svaka strategija sortiranja i kolona koju sortira
        public static IEnumerable<object[]> Strategije =>
        [
            [new SortStatistikaMajstor(), KoloneStatistike.Majstor],
            [new SortStatistikaKategorija(), KoloneStatistike.Kategorija],
            [new SortStatistikaMjesto(), KoloneStatistike.Lokacija],
            [new SortStatistikaOcjena(), KoloneStatistike.Ocjena],
            [new SortStatistikaPoslovi(), KoloneStatistike.Poslovi]
        ];

        // Stavke su namjerno izmiješane; po svakoj koloni redoslijed je ID 1 < 2 < 3
        private static IQueryable<MjesecnaStatistikaKompozicija> Statistika() => new List<MjesecnaStatistikaKompozicija>
        {
            Stavka(2, "B", 4.0m, 20),
            Stavka(3, "C", 5.0m, 30),
            Stavka(1, "A", 3.0m, 10)
        }.AsQueryable();

        private static MjesecnaStatistikaKompozicija Stavka(int id, string tekst, decimal ocjena, int poslovi) => new()
        {
            ID = id,
            Username = tekst,
            DisplayName = tekst,
            KategorijaNaziv = tekst,
            MjestoNaziv = tekst,
            ProsjecnaOcjena = ocjena,
            BrojPoslova = poslovi
        };

        [TestMethod]
        [DynamicData(nameof(Strategije))]
        public void KolonaSortiranja_Strategija_VracaSvojuKolonu(IStatistikaStrategy strategija, KoloneStatistike kolona)
        {
            Assert.AreEqual(kolona, strategija.KolonaSortiranja);
        }

        [TestMethod]
        [DynamicData(nameof(Strategije))]
        public void Primijeni_Rastuce_SortiraOdNajmanjeg(IStatistikaStrategy strategija, KoloneStatistike kolona)
        {
            var sortirano = strategija.Primijeni(Statistika(), Sortiranje.Ascending).ToList();

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, sortirano.Select(s => s.ID).ToArray(), kolona.ToString());
        }

        [TestMethod]
        [DynamicData(nameof(Strategije))]
        public void Primijeni_Silazno_SortiraOdNajveceg(IStatistikaStrategy strategija, KoloneStatistike kolona)
        {
            var sortirano = strategija.Primijeni(Statistika(), Sortiranje.Descending).ToList();

            CollectionAssert.AreEqual(new[] { 3, 2, 1 }, sortirano.Select(s => s.ID).ToArray(), kolona.ToString());
        }

        [TestMethod]
        public void Primijeni_PrazanUpit_VracaPrazanRezultat()
        {
            var sortirano = new SortStatistikaOcjena().Primijeni(Enumerable.Empty<MjesecnaStatistikaKompozicija>().AsQueryable(), Sortiranje.Descending);

            Assert.IsFalse(sortirano.Any());
        }
    }
}
