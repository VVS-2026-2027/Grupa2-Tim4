using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Helper;
using PopravkaBa.Application.Strategies.Interface;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Interface;
using PopravkaBa.Domain.Specifications.Subtype;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PopravkaBa.Application.Strategies.Implementation
{
    public class AdministratorStrategy : IPretragaStrategy
    {
        public KorisnickeUloge DajUlogu() { return KorisnickeUloge.Administrator; }
        public IEnumerable<string> DajDozvoljeneTabove()
               => ["Izvrsioci usluga", "Oglasi za popravke", "Oglasi za posao"];
        public string DajDefaultniTab() => "Izvrsioci usluga";

        private const int MaxBrojRijeci = 5;
        private const int MinDuzinaRijeci = 2;
        private const int Skala = 10;
        private const int MinTolerancija = 5;                                  // KM
        private const int MaxTolerancija = 50;                                 // KM
        private const int MinTolerancijaUDesetinkama = MinTolerancija * Skala; // 50
        private const int MaxTolerancijaUDesetinkama = MaxTolerancija * Skala; // 500
        public ISpecification<IzvrsilacUsluge>? NapraviIzvrsilacUslugeSpec(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Izvrsioci usluga") return null;

            ISpecification<IzvrsilacUsluge> spec = new AllSpecification<IzvrsilacUsluge>();

            if (filteri.KategorijaId.Any())
            {
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                     new KategorijaIzvrsilacSpecification<IzvrsilacUsluge>(filteri.KategorijaId));
            }

            if (filteri.Lokacija.Any())
            {
                spec = new AndSpecification<IzvrsilacUsluge>(
                    spec,
                    new MjestoIzvrsilacSpecification<IzvrsilacUsluge>(filteri.Lokacija));
            }

            if (!string.IsNullOrEmpty(filteri.KljucneRijeci))
            {
                var rijeci = filteri.KljucneRijeci.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var iskoristeneRijeci = new List<string>();

                foreach (var rijec in rijeci)
                {
                    if (iskoristeneRijeci.Count == 5)            // prihvata se najviše 5 riječi
                        break;

                    var malaSlova = rijec.ToLower();
                    if (malaSlova.Length < 2 || iskoristeneRijeci.Contains(malaSlova))
                        continue;                                // ako je rijec od jednog slova ili već iskorištena

                    iskoristeneRijeci.Add(malaSlova);

                    var kljuc = new OrSpecification<IzvrsilacUsluge>(
                        new KljucneRijeciOpisIzvrsiocaSpecification<IzvrsilacUsluge>(malaSlova),
                        new KljucneRijeciDisplayNameIzvrsiocaSpecification<IzvrsilacUsluge>(malaSlova));
                    spec = new AndSpecification<IzvrsilacUsluge>(spec, kljuc);
                }
            }

            // Tolerancija budžeta: radi se nad kopijama, parametar se ne mijenja
            int? minBudzet = filteri.MinBudzet;
            int? maxBudzet = filteri.MaxBudzet;

            if(minBudzet < maxBudzet)
            {
                if (filteri.FleksibilanBudzet && minBudzet.HasValue)
                {
                    var tolerancija = Math.Clamp(minBudzet.Value * 0.10m, 5m, 50m);
                    minBudzet = Math.Max(0, (int)Math.Floor(minBudzet.Value - tolerancija));
                }

                if (filteri.FleksibilanBudzet && maxBudzet.HasValue)
                {
                    var tolerancija = Math.Clamp(maxBudzet.Value * 0.10m, 5m, 50m);
                    maxBudzet = (int)Math.Ceiling(maxBudzet.Value + tolerancija);
                }
            }

            // Donja granica
            if (minBudzet.HasValue && !maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new GreaterThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, minBudzet.Value));

            // Gornja granica
            if (!minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new LessThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, maxBudzet.Value));

            // Obe granice
            if (minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new BetweenSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0,
                               minBudzet.Value,
                               maxBudzet.Value
                           ));

            if (filteri.MinOcjena.HasValue && filteri.MaxOcjena.HasValue)
            {
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new BetweenSpecification<IzvrsilacUsluge, decimal>(
                               m => m.ProsjecnaOcjena,
                               filteri.MinOcjena.Value,
                               filteri.MaxOcjena.Value
                           ));
            }

            var sortiranje = filteri.SortiranjeIzvrsilaca
                    ?? SortiranjeIzvrsilacaUsluga.ProsjecnaOcjena_Desc; // default

            spec = SortiranjeHelper.ApplyIzvrsilacSortiranje(spec, sortiranje);

            return spec;
        }
        public ISpecification<IzvrsilacUsluge>? NapraviIzvrsilacUslugeSpec1(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Izvrsioci usluga") return null;

            ISpecification<IzvrsilacUsluge> spec = new AllSpecification<IzvrsilacUsluge>();

            if (filteri.KategorijaId.Any())
            {
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                     new KategorijaIzvrsilacSpecification<IzvrsilacUsluge>(filteri.KategorijaId));
            }

            if (filteri.Lokacija.Any())
            {
                spec = new AndSpecification<IzvrsilacUsluge>(
                    spec,
                    new MjestoIzvrsilacSpecification<IzvrsilacUsluge>(filteri.Lokacija));
            }

            if (!string.IsNullOrEmpty(filteri.KljucneRijeci))
            {
                var rijeci = filteri.KljucneRijeci.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var iskoristeneRijeci = new List<string>();

                foreach (var rijec in rijeci)
                {
                    if (iskoristeneRijeci.Count == 5)            // prihvata se najviše 5 riječi
                        break;

                    if (rijec.Length < 2 || iskoristeneRijeci.Contains(rijec))
                        continue;                                // ako je rijec od jednog slova ili već iskorištena

                    iskoristeneRijeci.Add(rijec);

                    var kljuc = new OrSpecification<IzvrsilacUsluge>(
                        new KljucneRijeciOpisIzvrsiocaSpecification<IzvrsilacUsluge>(rijec),
                        new KljucneRijeciDisplayNameIzvrsiocaSpecification<IzvrsilacUsluge>(rijec));
                    spec = new AndSpecification<IzvrsilacUsluge>(spec, kljuc);
                }
            }

            // Tolerancija budžeta: radi se nad kopijama, parametar se ne mijenja
            int? minBudzet = filteri.MinBudzet;
            int? maxBudzet = filteri.MaxBudzet;

            if (minBudzet < maxBudzet)
            {
                if (filteri.FleksibilanBudzet && minBudzet.HasValue)
                {
                    var tolerancija = Math.Clamp(minBudzet.Value * 0.10m, 5m, 50m);
                    minBudzet = Math.Max(0, (int)Math.Floor(minBudzet.Value - tolerancija));
                }

                if (filteri.FleksibilanBudzet && maxBudzet.HasValue)
                {
                    var tolerancija = Math.Clamp(maxBudzet.Value * 0.10m, 5m, 50m);
                    maxBudzet = (int)Math.Ceiling(maxBudzet.Value + tolerancija);
                }
            }

            // Donja granica
            if (minBudzet.HasValue && !maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new GreaterThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, minBudzet.Value));

            // Gornja granica
            if (!minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new LessThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, maxBudzet.Value));

            // Obe granice
            if (minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new BetweenSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0,
                               minBudzet.Value,
                               maxBudzet.Value
                           ));

            if (filteri.MinOcjena.HasValue && filteri.MaxOcjena.HasValue)
            {
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new BetweenSpecification<IzvrsilacUsluge, decimal>(
                               m => m.ProsjecnaOcjena,
                               filteri.MinOcjena.Value,
                               filteri.MaxOcjena.Value
                           ));
            }

            var sortiranje = filteri.SortiranjeIzvrsilaca
                    ?? SortiranjeIzvrsilacaUsluga.ProsjecnaOcjena_Desc; // default

            spec = SortiranjeHelper.ApplyIzvrsilacSortiranje(spec, sortiranje);

            return spec;
        }

        public ISpecification<IzvrsilacUsluge>? NapraviIzvrsilacUslugeSpec2(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Izvrsioci usluga") return null;

            ISpecification<IzvrsilacUsluge> spec = new AllSpecification<IzvrsilacUsluge>();

            if (filteri.KategorijaId.Any())
            {
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                     new KategorijaIzvrsilacSpecification<IzvrsilacUsluge>(filteri.KategorijaId));
            }

            if (filteri.Lokacija.Any())
            {
                spec = new AndSpecification<IzvrsilacUsluge>(
                    spec,
                    new MjestoIzvrsilacSpecification<IzvrsilacUsluge>(filteri.Lokacija));
            }

            if (!string.IsNullOrEmpty(filteri.KljucneRijeci))
            {
                var rijeci = filteri.KljucneRijeci.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var iskoristeneRijeci = new HashSet<string>();

                foreach (var rijec in rijeci)
                {
                    if (iskoristeneRijeci.Count == 5)            // prihvata se najviše 5 riječi
                        break;

                    if (rijec.Length < 2 || iskoristeneRijeci.Contains(rijec))
                        continue;                                // ako je rijec od jednog slova ili već iskorištena

                    iskoristeneRijeci.Add(rijec);

                    var kljuc = new OrSpecification<IzvrsilacUsluge>(
                        new KljucneRijeciOpisIzvrsiocaSpecification<IzvrsilacUsluge>(rijec),
                        new KljucneRijeciDisplayNameIzvrsiocaSpecification<IzvrsilacUsluge>(rijec));
                    spec = new AndSpecification<IzvrsilacUsluge>(spec, kljuc);
                }
            }

            // Tolerancija budžeta: radi se nad kopijama, parametar se ne mijenja
            int? minBudzet = filteri.MinBudzet;
            int? maxBudzet = filteri.MaxBudzet;

            if (minBudzet < maxBudzet)
            {
                if (filteri.FleksibilanBudzet && minBudzet.HasValue)
                {
                    var tolerancija = Math.Clamp(minBudzet.Value * 0.10m, 5m, 50m);
                    minBudzet = Math.Max(0, (int)Math.Floor(minBudzet.Value - tolerancija));
                }

                if (filteri.FleksibilanBudzet && maxBudzet.HasValue)
                {
                    var tolerancija = Math.Clamp(maxBudzet.Value * 0.10m, 5m, 50m);
                    maxBudzet = (int)Math.Ceiling(maxBudzet.Value + tolerancija);
                }
            }

            // Donja granica
            if (minBudzet.HasValue && !maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new GreaterThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, minBudzet.Value));

            // Gornja granica
            if (!minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new LessThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, maxBudzet.Value));

            // Obe granice
            if (minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new BetweenSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0,
                               minBudzet.Value,
                               maxBudzet.Value
                           ));

            if (filteri.MinOcjena.HasValue && filteri.MaxOcjena.HasValue)
            {
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new BetweenSpecification<IzvrsilacUsluge, decimal>(
                               m => m.ProsjecnaOcjena,
                               filteri.MinOcjena.Value,
                               filteri.MaxOcjena.Value
                           ));
            }

            var sortiranje = filteri.SortiranjeIzvrsilaca
                    ?? SortiranjeIzvrsilacaUsluga.ProsjecnaOcjena_Desc; // default

            spec = SortiranjeHelper.ApplyIzvrsilacSortiranje(spec, sortiranje);

            return spec;
        }

        public ISpecification<IzvrsilacUsluge>? NapraviIzvrsilacUslugeSpec3(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Izvrsioci usluga") return null;

            ISpecification<IzvrsilacUsluge> spec = new AllSpecification<IzvrsilacUsluge>();

            if (filteri.KategorijaId.Any())
            {
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                     new KategorijaIzvrsilacSpecification<IzvrsilacUsluge>(filteri.KategorijaId));
            }

            if (filteri.Lokacija.Any())
            {
                spec = new AndSpecification<IzvrsilacUsluge>(
                    spec,
                    new MjestoIzvrsilacSpecification<IzvrsilacUsluge>(filteri.Lokacija));
            }

            spec = DodajKljucneRijeci(spec, filteri.KljucneRijeci);

            var (minBudzet, maxBudzet) = PrimijeniToleranciju(filteri);
            spec = DodajBudzet(spec, minBudzet, maxBudzet);

            if (filteri.MinOcjena.HasValue && filteri.MaxOcjena.HasValue)
            {
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new BetweenSpecification<IzvrsilacUsluge, decimal>(
                               m => m.ProsjecnaOcjena,
                               filteri.MinOcjena.Value,
                               filteri.MaxOcjena.Value
                           ));
            }

            var sortiranje = filteri.SortiranjeIzvrsilaca
                    ?? SortiranjeIzvrsilacaUsluga.ProsjecnaOcjena_Desc; // default

            spec = SortiranjeHelper.ApplyIzvrsilacSortiranje(spec, sortiranje);

            return spec;
        }

        private static ISpecification<IzvrsilacUsluge> DodajKljucneRijeci(
            ISpecification<IzvrsilacUsluge> spec, string? kljucneRijeci)
        {
            if (string.IsNullOrEmpty(kljucneRijeci)) return spec;

            var rijeci = kljucneRijeci.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var iskoristeneRijeci = new HashSet<string>();

            foreach (var rijec in rijeci)
            {
                if (iskoristeneRijeci.Count == MaxBrojRijeci)
                    break;

                if (rijec.Length < MinDuzinaRijeci || iskoristeneRijeci.Contains(rijec))
                    continue;                                // ako je rijec od jednog slova ili već iskorištena

                iskoristeneRijeci.Add(rijec);

                var kljuc = new OrSpecification<IzvrsilacUsluge>(
                    new KljucneRijeciOpisIzvrsiocaSpecification<IzvrsilacUsluge>(rijec),
                    new KljucneRijeciDisplayNameIzvrsiocaSpecification<IzvrsilacUsluge>(rijec));
                spec = new AndSpecification<IzvrsilacUsluge>(spec, kljuc);
            }

            return spec;
        }

        private static (int? min, int? max) PrimijeniToleranciju(FilterPretrageDto filteri)
        {
            // Tolerancija budžeta: radi se nad kopijama, parametar se ne mijenja
            int? minBudzet = filteri.MinBudzet;
            int? maxBudzet = filteri.MaxBudzet;

            if (filteri.FleksibilanBudzet && minBudzet < maxBudzet)
            {
                minBudzet = Math.Max(0, (Skala * minBudzet.Value - Math.Clamp(minBudzet.Value, MinTolerancijaUDesetinkama, MaxTolerancijaUDesetinkama)) / Skala);
                maxBudzet = (Skala * maxBudzet.Value + Math.Clamp(maxBudzet.Value, MinTolerancijaUDesetinkama, MaxTolerancijaUDesetinkama) + (Skala - 1)) / Skala;
            }

            return (minBudzet, maxBudzet);
        }

        private static ISpecification<IzvrsilacUsluge> DodajBudzet(
            ISpecification<IzvrsilacUsluge> spec, int? minBudzet, int? maxBudzet)
        {
            // Donja granica
            if (minBudzet.HasValue && !maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new GreaterThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, minBudzet.Value));

            // Gornja granica
            if (!minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new LessThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, maxBudzet.Value));

            // Obe granice
            if (minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new BetweenSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0,
                               minBudzet.Value,
                               maxBudzet.Value
                           ));

            return spec;
        }

        public ISpecification<OglasRadnoMjesto>? NapraviRadnoMjestoSpec(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Oglasi za posao") return null;

            ISpecification<OglasRadnoMjesto> spec = new AktivanSpecification<OglasRadnoMjesto>();

            if (filteri.KategorijaId.Any())
            {
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                     new KategorijaOglasSpecification<OglasRadnoMjesto>(filteri.KategorijaId));
            }

            if (filteri.Lokacija.Any())
            {
                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    new MjestoOglasSpecification<OglasRadnoMjesto>(filteri.Lokacija));
            }

            if (!string.IsNullOrEmpty(filteri.KljucneRijeci))
            {
                var kljuc = new OrSpecification<OglasRadnoMjesto>(
                    new KljucneRijeciOpisOglasaSpecification<OglasRadnoMjesto>(filteri.KljucneRijeci),
                    new KljucneRijeciNaslovOglasaSpecification<OglasRadnoMjesto>(filteri.KljucneRijeci));

                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    kljuc);
            }

            if (int.IsPositive(filteri.GodineIskustva ?? -1))
            {
                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    new GreaterThanOrEqualSpecification<OglasRadnoMjesto, int>(
                        m => m.MinIskustvo, filteri.GodineIskustva ?? 0));
            }

            if (filteri.TipZaposlenja.HasValue)
            {
                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    new VrstaZaposlenjaSpecification<OglasRadnoMjesto>(filteri.TipZaposlenja.Value));
            }

            //budzet u oglas radno mjesto predstavlja prihod
            if (filteri.MinBudzet.HasValue && !filteri.MaxBudzet.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new GreaterThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               o => o.MaxPrihod, filteri.MinBudzet.Value));

            if (!filteri.MinBudzet.HasValue && filteri.MaxBudzet.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new LessThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               o => o.MinPrihod, filteri.MaxBudzet.Value));

            if (filteri.MinBudzet.HasValue && filteri.MaxBudzet.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new PlataSpecification(
                               filteri.MinBudzet.Value,
                               filteri.MaxBudzet.Value));

            var sortiranje = filteri.SortiranjeRadnoMjesto
                 ?? SortiranjeOglasaRadnoMjesto.MinPrihod_Desc;

            spec = SortiranjeHelper.ApplyRadnoMjestoSortiranje(spec, sortiranje);

            return spec;
        }
        public ISpecification<OglasUsluge>? NapraviUslugeSpec(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Oglasi za popravke") return null;

            ISpecification<OglasUsluge> spec = new AktivanSpecification<OglasUsluge>();

            if (filteri.KategorijaId.Any())
            {
                spec = new AndSpecification<OglasUsluge>(spec,
                     new KategorijaOglasSpecification<OglasUsluge>(filteri.KategorijaId));
            }

            if (filteri.Lokacija.Any())
            {
                spec = new AndSpecification<OglasUsluge>(
                    spec,
                    new MjestoOglasSpecification<OglasUsluge>(filteri.Lokacija));
            }

            if (!string.IsNullOrEmpty(filteri.KljucneRijeci))
            {
                var kljuc = new OrSpecification<OglasUsluge>(
                    new KljucneRijeciOpisOglasaSpecification<OglasUsluge>(filteri.KljucneRijeci),
                    new KljucneRijeciNaslovOglasaSpecification<OglasUsluge>(filteri.KljucneRijeci));

                spec = new AndSpecification<OglasUsluge>(
                    spec,
                    kljuc);
            }

            if (filteri.MinBudzet.HasValue && !filteri.MaxBudzet.HasValue)
                spec = new AndSpecification<OglasUsluge>(spec,
                           new GreaterThanOrEqualSpecification<OglasUsluge, int>(
                               o => o.MaxBudzet, filteri.MinBudzet.Value));

            if (!filteri.MinBudzet.HasValue && filteri.MaxBudzet.HasValue)
                spec = new AndSpecification<OglasUsluge>(spec,
                           new LessThanOrEqualSpecification<OglasUsluge, int>(
                               o => o.MinBudzet, filteri.MaxBudzet.Value));

            if (filteri.MinBudzet.HasValue && filteri.MaxBudzet.HasValue)
                spec = new AndSpecification<OglasUsluge>(spec,
                           new BudzеtSpecification(
                               filteri.MinBudzet.Value,
                               filteri.MaxBudzet.Value));

            var sortiranje = filteri.SortiranjeUsluge
                ?? SortiranjeOglasaUsluge.MinBudzet_Desc;

            spec = SortiranjeHelper.ApplyUslugeSortiranje(spec, sortiranje);

            return spec;

        }
    }
}
