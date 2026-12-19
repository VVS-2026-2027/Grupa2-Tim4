using PopravkaBa.Application.Strategies.Implementation;
using PopravkaBa.Application.Strategies.Interface;
using PopravkaBa.Domain.Enums;

namespace PopravkaBa.Tests.Unit.Strategies
{
    [TestClass]
    public class StatistikaSortResolverTests
    {
        private static Mock<IStatistikaStrategy> StrategijaZa(KoloneStatistike kolona)
        {
            var mock = new Mock<IStatistikaStrategy>();
            mock.Setup(s => s.KolonaSortiranja).Returns(kolona);
            return mock;
        }

        [TestMethod]
        public void SortPo_PostojecaKolona_VracaStrategijuZaTuKolonu()
        {
            var ocjena = StrategijaZa(KoloneStatistike.Ocjena);
            var poslovi = StrategijaZa(KoloneStatistike.Poslovi);
            var resolver = new StatistikaSortResolver([ocjena.Object, poslovi.Object]);

            var rezultat = resolver.SortPo(KoloneStatistike.Poslovi);

            Assert.AreSame(poslovi.Object, rezultat);
        }

        [TestMethod]
        public void SortPo_KolonaBezStrategije_VracaStrategijuZaOcjenu()
        {
            var ocjena = StrategijaZa(KoloneStatistike.Ocjena);
            var resolver = new StatistikaSortResolver([ocjena.Object]);

            var rezultat = resolver.SortPo(KoloneStatistike.Majstor);

            Assert.AreSame(ocjena.Object, rezultat);
        }

        [TestMethod]
        public void Konstruktor_BezStrategijeZaOcjenu_BacaKeyNotFoundException()
        {
            var poslovi = StrategijaZa(KoloneStatistike.Poslovi);

            Assert.ThrowsException<KeyNotFoundException>(() => new StatistikaSortResolver([poslovi.Object]));
        }

        [TestMethod]
        public void Konstruktor_DvijeStrategijeZaIstuKolonu_BacaArgumentException()
        {
            var prva = StrategijaZa(KoloneStatistike.Ocjena);
            var druga = StrategijaZa(KoloneStatistike.Ocjena);

            Assert.ThrowsException<ArgumentException>(() => new StatistikaSortResolver([prva.Object, druga.Object]));
        }

        [TestMethod]
        public void SortPo_StvarneStrategije_VracaStrategijuOdgovarajucegTipa()
        {
            IStatistikaStrategy[] strategije =
            [
                new SortStatistikaMajstor(), new SortStatistikaKategorija(), new SortStatistikaMjesto(),
                new SortStatistikaOcjena(), new SortStatistikaPoslovi()
            ];
            var resolver = new StatistikaSortResolver(strategije);

            var rezultat = resolver.SortPo(KoloneStatistike.Lokacija);

            Assert.IsInstanceOfType(rezultat, typeof(SortStatistikaMjesto));
        }
    }
}
