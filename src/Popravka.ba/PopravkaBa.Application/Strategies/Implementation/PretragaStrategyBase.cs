using System.Linq.Expressions;
using PopravkaBa.Application.DTOs;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Interface;
using PopravkaBa.Domain.Specifications.Subtype;

namespace PopravkaBa.Application.Strategies.Implementation
{
    // Zajednički kod strategija koje vide oglase za posao (Administrator, Firma, Majstor)
    public abstract class PretragaStrategyBase
    {
        private const string TabOglasiZaPosao = "Oglasi za posao";
        private const SortiranjeOglasaRadnoMjesto PodrazumijevanoSortiranje = SortiranjeOglasaRadnoMjesto.MinPrihod_Desc;

        // Keširani izrazi; protected jer ih u AdministratorStrategy koriste i verzije NapraviRadnoMjestoSpec1-3
        protected static readonly Expression<Func<OglasRadnoMjesto, int>> MinIskustvoIzraz = o => o.MinIskustvo;
        protected static readonly Expression<Func<OglasRadnoMjesto, int>> MinPrihodIzraz = o => o.MinPrihod;
        protected static readonly Expression<Func<OglasRadnoMjesto, int>> MaxPrihodIzraz = o => o.MaxPrihod;

        // Lookup tabela: vrsta sortiranja -> (izraz, smjer)
        protected static readonly Dictionary<SortiranjeOglasaRadnoMjesto,
            (Expression<Func<OglasRadnoMjesto, object>> Izraz, bool Silazno)> TabelaSortiranja = new()
        {
            [SortiranjeOglasaRadnoMjesto.MinPrihod_Asc] = (o => o.MinPrihod, false),
            [SortiranjeOglasaRadnoMjesto.MinPrihod_Desc] = (o => o.MinPrihod, true),
            [SortiranjeOglasaRadnoMjesto.MaxPrihod_Asc] = (o => o.MaxPrihod, false),
            [SortiranjeOglasaRadnoMjesto.MaxPrihod_Desc] = (o => o.MaxPrihod, true)
        };

        // Refaktorisana verzija metode NapraviRadnoMjestoSpec (polazna tačka je NapraviRadnoMjestoSpec3)
        public ISpecification<OglasRadnoMjesto>? NapraviRadnoMjestoSpec4(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != TabOglasiZaPosao)
                return null;

            ISpecification<OglasRadnoMjesto> spec = new AktivanSpecification<OglasRadnoMjesto>();
            spec = DodajUslovKategorije(spec, filteri.KategorijaId);
            spec = DodajUslovLokacije(spec, filteri.Lokacija);
            spec = DodajUslovKljucnihRijeci(spec, filteri.KljucneRijeci);
            spec = DodajUslovIskustva(spec, filteri.GodineIskustva);
            spec = DodajUslovTipaZaposlenja(spec, filteri.TipZaposlenja);
            spec = DodajUslovPlate(spec, filteri.MinBudzet, filteri.MaxBudzet);

            return DodajSortiranje(spec, filteri.SortiranjeRadnoMjesto ?? PodrazumijevanoSortiranje);
        }

        private static ISpecification<OglasRadnoMjesto> DodajUslovKategorije(ISpecification<OglasRadnoMjesto> spec, List<int> kategorije)
        {
            var validne = IzdvojiValidneIdeve(kategorije);
            if (validne.Count == 0)
                return spec;

            return new AndSpecification<OglasRadnoMjesto>(spec,
                new KategorijaOglasSpecification<OglasRadnoMjesto>(validne));
        }

        private static ISpecification<OglasRadnoMjesto> DodajUslovLokacije(ISpecification<OglasRadnoMjesto> spec, List<int> lokacije)
        {
            var validne = IzdvojiValidneIdeve(lokacije);
            if (validne.Count == 0)
                return spec;

            return new AndSpecification<OglasRadnoMjesto>(spec,
                new MjestoOglasSpecification<OglasRadnoMjesto>(validne));
        }

        private static ISpecification<OglasRadnoMjesto> DodajUslovKljucnihRijeci(ISpecification<OglasRadnoMjesto> spec, string? kljucneRijeci)
        {
            if (string.IsNullOrEmpty(kljucneRijeci))
                return spec;

            return new AndSpecification<OglasRadnoMjesto>(spec,
                new OrSpecification<OglasRadnoMjesto>(
                    new KljucneRijeciOpisOglasaSpecification<OglasRadnoMjesto>(kljucneRijeci),
                    new KljucneRijeciNaslovOglasaSpecification<OglasRadnoMjesto>(kljucneRijeci)));
        }

        private static ISpecification<OglasRadnoMjesto> DodajUslovIskustva(ISpecification<OglasRadnoMjesto> spec, int? godineIskustva)
        {
            if (godineIskustva is not int godine || godine < 0)
                return spec;

            return new AndSpecification<OglasRadnoMjesto>(spec,
                new GreaterThanOrEqualSpecification<OglasRadnoMjesto, int>(MinIskustvoIzraz, godine));
        }

        private static ISpecification<OglasRadnoMjesto> DodajUslovTipaZaposlenja(ISpecification<OglasRadnoMjesto> spec, VrstaZaposlenja? tipZaposlenja)
        {
            if (tipZaposlenja is not VrstaZaposlenja tip)
                return spec;

            return new AndSpecification<OglasRadnoMjesto>(spec,
                new VrstaZaposlenjaSpecification<OglasRadnoMjesto>(tip));
        }

        private static ISpecification<OglasRadnoMjesto> DodajSortiranje(ISpecification<OglasRadnoMjesto> spec, SortiranjeOglasaRadnoMjesto sortiranje)
        {
            if (!TabelaSortiranja.TryGetValue(sortiranje, out var pravilo))
                return spec;

            return new SortiranjeSpecification<OglasRadnoMjesto>(spec, pravilo.Izraz, pravilo.Silazno);
        }

        // Budžet iz filtera u oglasu za radno mjesto predstavlja platu; granice se zamijene ako je min > max
        private static ISpecification<OglasRadnoMjesto> DodajUslovPlate(ISpecification<OglasRadnoMjesto> spec, int? minPlata, int? maxPlata)
        {
            if (minPlata is int min && maxPlata is int max)
                return new AndSpecification<OglasRadnoMjesto>(spec,
                    new PlataSpecification(Math.Min(min, max), Math.Max(min, max)));

            if (minPlata is int samoMin)
                return new AndSpecification<OglasRadnoMjesto>(spec,
                    new GreaterThanOrEqualSpecification<OglasRadnoMjesto, int>(MaxPrihodIzraz, samoMin));

            if (maxPlata is int samoMax)
                return new AndSpecification<OglasRadnoMjesto>(spec,
                    new LessThanOrEqualSpecification<OglasRadnoMjesto, int>(MinPrihodIzraz, samoMax));

            return spec;
        }

        // Izbacuje nevalidne (<= 0) i duple ID-eve, redoslijed ostaje isti
        private static List<int> IzdvojiValidneIdeve(List<int> idevi)
        {
            var validni = new List<int>();
            var vidjeni = new HashSet<int>();
            foreach (int id in idevi)
            {
                if (id > 0 && vidjeni.Add(id))
                    validni.Add(id);
            }

            return validni;
        }
    }
}
