using PopravkaBa.Application.Strategies.Helper;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Interface;
using PopravkaBa.Domain.Specifications.Subtype;

namespace PopravkaBa.Tests.Unit.Strategies
{
    [TestClass]
    public class SortiranjeHelperTests
    {
        private readonly ISpecification<IzvrsilacUsluge> _izvrsiociSpec = new AllSpecification<IzvrsilacUsluge>();
        private readonly ISpecification<OglasUsluge> _uslugeSpec = new AktivanSpecification<OglasUsluge>();
        private readonly ISpecification<OglasRadnoMjesto> _posaoSpec = new AktivanSpecification<OglasRadnoMjesto>();

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void ApplySortiranje_Smjer_PostavljaOdgovarajuciRedoslijed(bool silazno)
        {
            var spec = SortiranjeHelper.ApplySortiranje(_izvrsiociSpec, m => m.ProsjecnaOcjena, silazno);

            Assert.AreEqual(silazno, spec.OrderByDescending != null);
            Assert.AreEqual(!silazno, spec.OrderBy != null);
        }

        [TestMethod]
        public void ApplySortiranje_UnutrasnjaSpecifikacija_ZadrzavaIstiFilter()
        {
            var spec = SortiranjeHelper.ApplySortiranje(_uslugeSpec, o => o.MinBudzet, false);

            var predikat = spec.ToExpression().Compile();
            Assert.IsTrue(predikat(new OglasUsluge { StatusOglasa = Status.Aktivan }));
            Assert.IsFalse(predikat(new OglasUsluge { StatusOglasa = Status.Neaktivan }));
        }

        // ---------------- Izvršioci ----------------

        [TestMethod]
        public void ApplyIzvrsilacSortiranje_SortiranjeNull_VracaIstuSpecifikaciju()
        {
            var rezultat = SortiranjeHelper.ApplyIzvrsilacSortiranje(_izvrsiociSpec, null);

            Assert.AreSame(_izvrsiociSpec, rezultat);
        }

        [TestMethod]
        public void ApplyIzvrsilacSortiranje_NepoznataVrijednost_VracaIstuSpecifikaciju()
        {
            var rezultat = SortiranjeHelper.ApplyIzvrsilacSortiranje(_izvrsiociSpec, (SortiranjeIzvrsilacaUsluga)99);

            Assert.AreSame(_izvrsiociSpec, rezultat);
        }

        [TestMethod]
        [DataRow(SortiranjeIzvrsilacaUsluga.ProsjecnaOcjena_Asc, false)]
        [DataRow(SortiranjeIzvrsilacaUsluga.ProsjecnaOcjena_Desc, true)]
        [DataRow(SortiranjeIzvrsilacaUsluga.MinCijena_Asc, false)]
        [DataRow(SortiranjeIzvrsilacaUsluga.MinCijena_Desc, true)]
        public void ApplyIzvrsilacSortiranje_VrstaSortiranja_PostavljaSmjer(SortiranjeIzvrsilacaUsluga sortiranje, bool silazno)
        {
            var rezultat = (SortiranjeSpecification<IzvrsilacUsluge>)SortiranjeHelper.ApplyIzvrsilacSortiranje(_izvrsiociSpec, sortiranje);

            Assert.AreEqual(silazno, rezultat.OrderByDescending != null);
        }

        [TestMethod]
        public void ApplyIzvrsilacSortiranje_PoOcjeni_KljucJeProsjecnaOcjena()
        {
            var rezultat = (SortiranjeSpecification<IzvrsilacUsluge>)SortiranjeHelper.ApplyIzvrsilacSortiranje(
                _izvrsiociSpec, SortiranjeIzvrsilacaUsluga.ProsjecnaOcjena_Asc);

            var kljuc = rezultat.OrderBy!.Compile()(new Majstor { ProsjecnaOcjena = 4.2m });

            Assert.AreEqual(4.2m, kljuc);
        }

        [TestMethod]
        public void ApplyIzvrsilacSortiranje_PoCijeniRastuceBezCijene_IzvrsilacIdeNaKraj()
        {
            var rezultat = (SortiranjeSpecification<IzvrsilacUsluge>)SortiranjeHelper.ApplyIzvrsilacSortiranje(
                _izvrsiociSpec, SortiranjeIzvrsilacaUsluga.MinCijena_Asc);

            var kljuc = rezultat.OrderBy!.Compile()(new Majstor { MinCijenaUsluge = null });

            Assert.AreEqual(int.MaxValue, kljuc);
        }

        [TestMethod]
        public void ApplyIzvrsilacSortiranje_PoCijeniSilaznoBezCijene_IzvrsilacIdeNaKraj()
        {
            var rezultat = (SortiranjeSpecification<IzvrsilacUsluge>)SortiranjeHelper.ApplyIzvrsilacSortiranje(
                _izvrsiociSpec, SortiranjeIzvrsilacaUsluga.MinCijena_Desc);

            var kljuc = rezultat.OrderByDescending!.Compile()(new Majstor { MinCijenaUsluge = null });

            Assert.AreEqual(-1, kljuc);
        }

        [TestMethod]
        public void ApplyIzvrsilacSortiranje_PoCijeniSaCijenom_KljucJeCijena()
        {
            var rezultat = (SortiranjeSpecification<IzvrsilacUsluge>)SortiranjeHelper.ApplyIzvrsilacSortiranje(
                _izvrsiociSpec, SortiranjeIzvrsilacaUsluga.MinCijena_Desc);

            var kljuc = rezultat.OrderByDescending!.Compile()(new Majstor { MinCijenaUsluge = 35 });

            Assert.AreEqual(35, kljuc);
        }

        // ---------------- Oglasi za usluge ----------------

        [TestMethod]
        public void ApplyUslugeSortiranje_SortiranjeNull_VracaIstuSpecifikaciju()
        {
            Assert.AreSame(_uslugeSpec, SortiranjeHelper.ApplyUslugeSortiranje(_uslugeSpec, null));
        }

        [TestMethod]
        public void ApplyUslugeSortiranje_NepoznataVrijednost_VracaIstuSpecifikaciju()
        {
            Assert.AreSame(_uslugeSpec, SortiranjeHelper.ApplyUslugeSortiranje(_uslugeSpec, (SortiranjeOglasaUsluge)99));
        }

        [TestMethod]
        [DataRow(SortiranjeOglasaUsluge.MinBudzet_Asc, false, 50)]
        [DataRow(SortiranjeOglasaUsluge.MinBudzet_Desc, true, 50)]
        [DataRow(SortiranjeOglasaUsluge.MaxBudzet_Asc, false, 150)]
        [DataRow(SortiranjeOglasaUsluge.MaxBudzet_Desc, true, 150)]
        public void ApplyUslugeSortiranje_VrstaSortiranja_PostavljaSmjerIKljuc(SortiranjeOglasaUsluge sortiranje, bool silazno, int ocekivaniKljuc)
        {
            var rezultat = (SortiranjeSpecification<OglasUsluge>)SortiranjeHelper.ApplyUslugeSortiranje(_uslugeSpec, sortiranje);

            var izraz = silazno ? rezultat.OrderByDescending : rezultat.OrderBy;
            Assert.IsNotNull(izraz);
            Assert.AreEqual(ocekivaniKljuc, izraz.Compile()(new OglasUsluge { MinBudzet = 50, MaxBudzet = 150 }));
        }

        // ---------------- Oglasi za posao ----------------

        [TestMethod]
        public void ApplyRadnoMjestoSortiranje_SortiranjeNull_VracaIstuSpecifikaciju()
        {
            Assert.AreSame(_posaoSpec, SortiranjeHelper.ApplyRadnoMjestoSortiranje(_posaoSpec, null));
        }

        [TestMethod]
        public void ApplyRadnoMjestoSortiranje_NepoznataVrijednost_VracaIstuSpecifikaciju()
        {
            Assert.AreSame(_posaoSpec, SortiranjeHelper.ApplyRadnoMjestoSortiranje(_posaoSpec, (SortiranjeOglasaRadnoMjesto)99));
        }

        [TestMethod]
        [DataRow(SortiranjeOglasaRadnoMjesto.MinPrihod_Asc, false, 1000)]
        [DataRow(SortiranjeOglasaRadnoMjesto.MinPrihod_Desc, true, 1000)]
        [DataRow(SortiranjeOglasaRadnoMjesto.MaxPrihod_Asc, false, 1500)]
        [DataRow(SortiranjeOglasaRadnoMjesto.MaxPrihod_Desc, true, 1500)]
        public void ApplyRadnoMjestoSortiranje_VrstaSortiranja_PostavljaSmjerIKljuc(SortiranjeOglasaRadnoMjesto sortiranje, bool silazno, int ocekivaniKljuc)
        {
            var rezultat = (SortiranjeSpecification<OglasRadnoMjesto>)SortiranjeHelper.ApplyRadnoMjestoSortiranje(_posaoSpec, sortiranje);

            var izraz = silazno ? rezultat.OrderByDescending : rezultat.OrderBy;
            Assert.IsNotNull(izraz);
            Assert.AreEqual(ocekivaniKljuc, izraz.Compile()(new OglasRadnoMjesto { MinPrihod = 1000, MaxPrihod = 1500 }));
        }
    }
}
