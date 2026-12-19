using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Implementation;
using PopravkaBa.Application.Strategies.Interface;
using PopravkaBa.Domain.Enums;

namespace PopravkaBa.Tests.Unit.Strategies
{
    // Konkretne strategije pretrage. Testovi se nasljeđuju iz zajedničkih baznih klasa,
    // tako da se isto ponašanje provjerava za svaku ulogu bez dupliciranja koda.

    [TestClass]
    public class AdministratorStrategyTests : PretragaStrategijaSaOglasimaZaPosaoTests
    {
        protected override IPretragaStrategy KreirajStrategiju() => new AdministratorStrategy();
        protected override KorisnickeUloge OcekivanaUloga => KorisnickeUloge.Administrator;
    }

    [TestClass]
    public class FirmaStrategyTests : PretragaStrategijaSaOglasimaZaPosaoTests
    {
        protected override IPretragaStrategy KreirajStrategiju() => new FirmaStrategy();
        protected override KorisnickeUloge OcekivanaUloga => KorisnickeUloge.Firma;
    }

    [TestClass]
    public class MajstorStrategyTests : PretragaStrategijaSaOglasimaZaPosaoTests
    {
        protected override IPretragaStrategy KreirajStrategiju() => new MajstorStrategy();
        protected override KorisnickeUloge OcekivanaUloga => KorisnickeUloge.Majstor;
    }

    [TestClass]
    public class KlijentStrategyTests : PretragaStrategijaZajednickiTests
    {
        protected override IPretragaStrategy KreirajStrategiju() => new KlijentStrategy();
        protected override KorisnickeUloge OcekivanaUloga => KorisnickeUloge.Klijent;
        protected override string[] OcekivaniTabovi => [TabIzvrsioci, TabUsluge];

        [TestMethod]
        [DataRow(TabPosao)]
        [DataRow(TabIzvrsioci)]
        public void NapraviRadnoMjestoSpec_BiloKojiTab_VracaNull(string tab)
        {
            var spec = Strategija.NapraviRadnoMjestoSpec(new FilterPretrageDto { AktivniTab = tab });

            Assert.IsNull(spec);
        }
    }
}
