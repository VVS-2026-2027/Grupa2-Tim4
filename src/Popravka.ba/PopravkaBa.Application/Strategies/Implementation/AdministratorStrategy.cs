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
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PopravkaBa.Application.Strategies.Implementation
{
    public class AdministratorStrategy : IPretragaStrategy
    {
        private const string TabOglasiZaPosao = "Oglasi za posao";
        private const SortiranjeOglasaRadnoMjesto PodrazumijevanoSortiranje = SortiranjeOglasaRadnoMjesto.MinPrihod_Desc;

        // Keširani izrazi za NapraviRadnoMjestoSpec1 i naredne verzije
        private static readonly Expression<Func<OglasRadnoMjesto, int>> MinIskustvoIzraz = o => o.MinIskustvo;
        private static readonly Expression<Func<OglasRadnoMjesto, int>> MinPrihodIzraz = o => o.MinPrihod;
        private static readonly Expression<Func<OglasRadnoMjesto, int>> MaxPrihodIzraz = o => o.MaxPrihod;

        // Lookup tabela za NapraviRadnoMjestoSpec3: vrsta sortiranja -> (izraz, smjer)
        private static readonly Dictionary<SortiranjeOglasaRadnoMjesto,
            (Expression<Func<OglasRadnoMjesto, object>> Izraz, bool Silazno)> TabelaSortiranja = new()
        {
            [SortiranjeOglasaRadnoMjesto.MinPrihod_Asc] = (o => o.MinPrihod, false),
            [SortiranjeOglasaRadnoMjesto.MinPrihod_Desc] = (o => o.MinPrihod, true),
            [SortiranjeOglasaRadnoMjesto.MaxPrihod_Asc] = (o => o.MaxPrihod, false),
            [SortiranjeOglasaRadnoMjesto.MaxPrihod_Desc] = (o => o.MaxPrihod, true)
        };

        public KorisnickeUloge DajUlogu() { return KorisnickeUloge.Administrator; }
        public IEnumerable<string> DajDozvoljeneTabove()
               => ["Izvrsioci usluga", "Oglasi za popravke", "Oglasi za posao"];
        public string DajDefaultniTab() => "Izvrsioci usluga";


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
                var kljuc = new OrSpecification<IzvrsilacUsluge>(
                    new KljucneRijeciOpisIzvrsiocaSpecification<IzvrsilacUsluge>(filteri.KljucneRijeci),
                    new KljucneRijeciDisplayNameIzvrsiocaSpecification<IzvrsilacUsluge>(filteri.KljucneRijeci));
                spec = new AndSpecification<IzvrsilacUsluge>(spec, kljuc);
            }

            // Donja granica
            if (filteri.MinBudzet.HasValue && !filteri.MaxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new GreaterThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, filteri.MinBudzet.Value));

            // Gornja granica
            if (!filteri.MinBudzet.HasValue && filteri.MaxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new LessThanOrEqualSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0, filteri.MaxBudzet.Value));

            // Obe granice
            if (filteri.MinBudzet.HasValue && filteri.MaxBudzet.HasValue)
                spec = new AndSpecification<IzvrsilacUsluge>(spec,
                           new BetweenSpecification<IzvrsilacUsluge, int>(
                               o => o.MinCijenaUsluge ?? 0,
                               filteri.MinBudzet.Value,
                               filteri.MaxBudzet.Value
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
        public ISpecification<OglasRadnoMjesto>? NapraviRadnoMjestoSpec(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Oglasi za posao")                          // čvor 1
                return null;                                                      // čvor 2

            // Proširenje: izbacivanje nevalidnih (<= 0) i duplih ID-eva kategorija
            var kategorije = new List<int>();                                     // čvor 3
            foreach (int id in filteri.KategorijaId)                              // čvor 4
            {
                if (id > 0                                                        // čvor 5
                    && !kategorije.Contains(id))                                  // čvor 6
                    kategorije.Add(id);                                           // čvor 7
            }

            // Proširenje: izbacivanje nevalidnih (<= 0) i duplih ID-eva lokacija
            var lokacije = new List<int>();                                       // čvor 8
            foreach (int id in filteri.Lokacija)                                  // čvor 9
            {
                if (id > 0                                                        // čvor 10
                    && !lokacije.Contains(id))                                    // čvor 11
                    lokacije.Add(id);                                             // čvor 12
            }

            // Proširenje: zamjena granica plate kad je min > max
            int? minPlata = filteri.MinBudzet;                                    // čvor 13
            int? maxPlata = filteri.MaxBudzet;
            if (minPlata > maxPlata)                                              // čvor 14 (false ako je neka granica null)
                (minPlata, maxPlata) = (maxPlata, minPlata);                      // čvor 15

            ISpecification<OglasRadnoMjesto> spec =
                new AktivanSpecification<OglasRadnoMjesto>();                     // čvor 16

            if (kategorije.Any())                                                 // čvor 17
            {
                spec = new AndSpecification<OglasRadnoMjesto>(spec,               // čvor 18
                     new KategorijaOglasSpecification<OglasRadnoMjesto>(kategorije));
            }

            if (lokacije.Any())                                                   // čvor 19
            {
                spec = new AndSpecification<OglasRadnoMjesto>(                    // čvor 20
                    spec,
                    new MjestoOglasSpecification<OglasRadnoMjesto>(lokacije));
            }

            if (!string.IsNullOrEmpty(filteri.KljucneRijeci))                     // čvor 21
            {
                var kljuc = new OrSpecification<OglasRadnoMjesto>(                // čvor 22
                    new KljucneRijeciOpisOglasaSpecification<OglasRadnoMjesto>(filteri.KljucneRijeci),
                    new KljucneRijeciNaslovOglasaSpecification<OglasRadnoMjesto>(filteri.KljucneRijeci));

                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    kljuc);
            }

            if (int.IsPositive(filteri.GodineIskustva ?? -1))                     // čvor 23 (??), 24 (-1), 25 (IsPositive)
            {
                spec = new AndSpecification<OglasRadnoMjesto>(                    // čvor 28
                    spec,
                    new GreaterThanOrEqualSpecification<OglasRadnoMjesto, int>(
                        m => m.MinIskustvo, filteri.GodineIskustva ?? 0));        // čvor 26 (??), 27 (0)
            }

            if (filteri.TipZaposlenja.HasValue)                                   // čvor 29
            {
                spec = new AndSpecification<OglasRadnoMjesto>(                    // čvor 30
                    spec,
                    new VrstaZaposlenjaSpecification<OglasRadnoMjesto>(filteri.TipZaposlenja.Value));
            }

            //budzet u oglas radno mjesto predstavlja prihod
            if (minPlata.HasValue                                                 // čvor 31
                && !maxPlata.HasValue)                                            // čvor 32
                spec = new AndSpecification<OglasRadnoMjesto>(spec,               // čvor 33
                           new GreaterThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               o => o.MaxPrihod, minPlata.Value));

            if (!minPlata.HasValue                                                // čvor 34
                && maxPlata.HasValue)                                             // čvor 35
                spec = new AndSpecification<OglasRadnoMjesto>(spec,               // čvor 36
                           new LessThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               o => o.MinPrihod, maxPlata.Value));

            if (minPlata.HasValue                                                 // čvor 37
                && maxPlata.HasValue)                                             // čvor 38
                spec = new AndSpecification<OglasRadnoMjesto>(spec,               // čvor 39
                           new PlataSpecification(
                               minPlata.Value,
                               maxPlata.Value));

            var sortiranje = filteri.SortiranjeRadnoMjesto                        // čvor 40 (??)
                 ?? SortiranjeOglasaRadnoMjesto.MinPrihod_Desc;                   // čvor 41

            spec = SortiranjeHelper.ApplyRadnoMjestoSortiranje(spec, sortiranje); // čvor 42

            return spec;
        }                                                                         // čvor 43 (izlaz)

        // Code tuning 1: korištenje keširanja (tuning podataka).
        // Izrazi nad poljima oglasa su uvijek isti, pa se prave jednom, a ne pri svakom pozivu.
        public ISpecification<OglasRadnoMjesto>? NapraviRadnoMjestoSpec1(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Oglasi za posao")
                return null;

            // Proširenje: izbacivanje nevalidnih (<= 0) i duplih ID-eva kategorija
            var kategorije = new List<int>();
            foreach (int id in filteri.KategorijaId)
            {
                if (id > 0
                    && !kategorije.Contains(id))
                    kategorije.Add(id);
            }

            // Proširenje: izbacivanje nevalidnih (<= 0) i duplih ID-eva lokacija
            var lokacije = new List<int>();
            foreach (int id in filteri.Lokacija)
            {
                if (id > 0
                    && !lokacije.Contains(id))
                    lokacije.Add(id);
            }

            // Proširenje: zamjena granica plate kad je min > max
            int? minPlata = filteri.MinBudzet;
            int? maxPlata = filteri.MaxBudzet;
            if (minPlata > maxPlata)
                (minPlata, maxPlata) = (maxPlata, minPlata);

            ISpecification<OglasRadnoMjesto> spec =
                new AktivanSpecification<OglasRadnoMjesto>();

            if (kategorije.Any())
            {
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                     new KategorijaOglasSpecification<OglasRadnoMjesto>(kategorije));
            }

            if (lokacije.Any())
            {
                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    new MjestoOglasSpecification<OglasRadnoMjesto>(lokacije));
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
                        MinIskustvoIzraz, filteri.GodineIskustva ?? 0));
            }

            if (filteri.TipZaposlenja.HasValue)
            {
                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    new VrstaZaposlenjaSpecification<OglasRadnoMjesto>(filteri.TipZaposlenja.Value));
            }

            //budzet u oglas radno mjesto predstavlja prihod
            if (minPlata.HasValue
                && !maxPlata.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new GreaterThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               MaxPrihodIzraz, minPlata.Value));

            if (!minPlata.HasValue
                && maxPlata.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new LessThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               MinPrihodIzraz, maxPlata.Value));

            if (minPlata.HasValue
                && maxPlata.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new PlataSpecification(
                               minPlata.Value,
                               maxPlata.Value));

            var sortiranje = filteri.SortiranjeRadnoMjesto
                 ?? SortiranjeOglasaRadnoMjesto.MinPrihod_Desc;

            spec = SortiranjeHelper.ApplyRadnoMjestoSortiranje(spec, sortiranje);

            return spec;
        }

        // Code tuning 2: korištenje suplementarnog indeksa (tuning podataka).
        // HashSet pamti već viđene ID-eve, pa provjera duplikata ne prolazi kroz cijelu listu.
        public ISpecification<OglasRadnoMjesto>? NapraviRadnoMjestoSpec2(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Oglasi za posao")
                return null;

            // Proširenje: izbacivanje nevalidnih (<= 0) i duplih ID-eva kategorija
            var kategorije = new List<int>();
            var vidjeneKategorije = new HashSet<int>();
            foreach (int id in filteri.KategorijaId)
            {
                if (id > 0
                    && vidjeneKategorije.Add(id))
                    kategorije.Add(id);
            }

            // Proširenje: izbacivanje nevalidnih (<= 0) i duplih ID-eva lokacija
            var lokacije = new List<int>();
            var vidjeneLokacije = new HashSet<int>();
            foreach (int id in filteri.Lokacija)
            {
                if (id > 0
                    && vidjeneLokacije.Add(id))
                    lokacije.Add(id);
            }

            // Proširenje: zamjena granica plate kad je min > max
            int? minPlata = filteri.MinBudzet;
            int? maxPlata = filteri.MaxBudzet;
            if (minPlata > maxPlata)
                (minPlata, maxPlata) = (maxPlata, minPlata);

            ISpecification<OglasRadnoMjesto> spec =
                new AktivanSpecification<OglasRadnoMjesto>();

            if (kategorije.Any())
            {
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                     new KategorijaOglasSpecification<OglasRadnoMjesto>(kategorije));
            }

            if (lokacije.Any())
            {
                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    new MjestoOglasSpecification<OglasRadnoMjesto>(lokacije));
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
                        MinIskustvoIzraz, filteri.GodineIskustva ?? 0));
            }

            if (filteri.TipZaposlenja.HasValue)
            {
                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    new VrstaZaposlenjaSpecification<OglasRadnoMjesto>(filteri.TipZaposlenja.Value));
            }

            //budzet u oglas radno mjesto predstavlja prihod
            if (minPlata.HasValue
                && !maxPlata.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new GreaterThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               MaxPrihodIzraz, minPlata.Value));

            if (!minPlata.HasValue
                && maxPlata.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new LessThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               MinPrihodIzraz, maxPlata.Value));

            if (minPlata.HasValue
                && maxPlata.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new PlataSpecification(
                               minPlata.Value,
                               maxPlata.Value));

            var sortiranje = filteri.SortiranjeRadnoMjesto
                 ?? SortiranjeOglasaRadnoMjesto.MinPrihod_Desc;

            spec = SortiranjeHelper.ApplyRadnoMjestoSortiranje(spec, sortiranje);

            return spec;
        }

        // Code tuning 3: korištenje lookup tabele (tuning logičkih iskaza).
        // Switch koji pri svakom pozivu pravi novi izraz za sortiranje zamijenjen je tabelom gotovih izraza.
        public ISpecification<OglasRadnoMjesto>? NapraviRadnoMjestoSpec3(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != "Oglasi za posao")
                return null;

            // Proširenje: izbacivanje nevalidnih (<= 0) i duplih ID-eva kategorija
            var kategorije = new List<int>();
            var vidjeneKategorije = new HashSet<int>();
            foreach (int id in filteri.KategorijaId)
            {
                if (id > 0
                    && vidjeneKategorije.Add(id))
                    kategorije.Add(id);
            }

            // Proširenje: izbacivanje nevalidnih (<= 0) i duplih ID-eva lokacija
            var lokacije = new List<int>();
            var vidjeneLokacije = new HashSet<int>();
            foreach (int id in filteri.Lokacija)
            {
                if (id > 0
                    && vidjeneLokacije.Add(id))
                    lokacije.Add(id);
            }

            // Proširenje: zamjena granica plate kad je min > max
            int? minPlata = filteri.MinBudzet;
            int? maxPlata = filteri.MaxBudzet;
            if (minPlata > maxPlata)
                (minPlata, maxPlata) = (maxPlata, minPlata);

            ISpecification<OglasRadnoMjesto> spec =
                new AktivanSpecification<OglasRadnoMjesto>();

            if (kategorije.Any())
            {
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                     new KategorijaOglasSpecification<OglasRadnoMjesto>(kategorije));
            }

            if (lokacije.Any())
            {
                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    new MjestoOglasSpecification<OglasRadnoMjesto>(lokacije));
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
                        MinIskustvoIzraz, filteri.GodineIskustva ?? 0));
            }

            if (filteri.TipZaposlenja.HasValue)
            {
                spec = new AndSpecification<OglasRadnoMjesto>(
                    spec,
                    new VrstaZaposlenjaSpecification<OglasRadnoMjesto>(filteri.TipZaposlenja.Value));
            }

            //budzet u oglas radno mjesto predstavlja prihod
            if (minPlata.HasValue
                && !maxPlata.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new GreaterThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               MaxPrihodIzraz, minPlata.Value));

            if (!minPlata.HasValue
                && maxPlata.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new LessThanOrEqualSpecification<OglasRadnoMjesto, int>(
                               MinPrihodIzraz, maxPlata.Value));

            if (minPlata.HasValue
                && maxPlata.HasValue)
                spec = new AndSpecification<OglasRadnoMjesto>(spec,
                           new PlataSpecification(
                               minPlata.Value,
                               maxPlata.Value));

            var sortiranje = filteri.SortiranjeRadnoMjesto
                 ?? SortiranjeOglasaRadnoMjesto.MinPrihod_Desc;

            if (TabelaSortiranja.TryGetValue(sortiranje, out var pravilo))
                spec = new SortiranjeSpecification<OglasRadnoMjesto>(spec, pravilo.Izraz, pravilo.Silazno);

            return spec;
        }

        // Refaktorisana verzija (polazna tačka je NapraviRadnoMjestoSpec3)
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
