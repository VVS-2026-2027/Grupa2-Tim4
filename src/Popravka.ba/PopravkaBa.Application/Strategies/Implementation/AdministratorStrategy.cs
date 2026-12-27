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
        private const int MinDuzinaRijeci = 2;
        private const int MaxBrojRijeci = 5;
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
                // PROSIRENJE 1: filtriranje po svakoj rijeci posebno (opis ILI naslov),
                // preskacu se prekratke rijeci i duplikati, najvise MaxBrojRijeci rijeci
                var rijeci = filteri.KljucneRijeci.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var iskoristene = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                int brojRijeci = 0;

                foreach (var rijec in rijeci)
                {
                    if (rijec.Length < MinDuzinaRijeci || !iskoristene.Add(rijec))
                        continue;

                    var kljuc = new OrSpecification<OglasUsluge>(
                        new KljucneRijeciOpisOglasaSpecification<OglasUsluge>(rijec),
                        new KljucneRijeciNaslovOglasaSpecification<OglasUsluge>(rijec));
                    spec = new AndSpecification<OglasUsluge>(spec, kljuc);

                    brojRijeci++;
                    if (brojRijeci == MaxBrojRijeci)
                        break;
                }
            }

            // PROSIRENJE 2: zamjena granica budzeta kad je min > max
            int? minBudzet = filteri.MinBudzet;
            int? maxBudzet = filteri.MaxBudzet;
            if (minBudzet > maxBudzet)
                (minBudzet, maxBudzet) = (maxBudzet, minBudzet);

            if (minBudzet.HasValue && !maxBudzet.HasValue)
                spec = new AndSpecification<OglasUsluge>(spec,
                           new GreaterThanOrEqualSpecification<OglasUsluge, int>(
                               o => o.MaxBudzet, minBudzet.Value));

            if (!minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<OglasUsluge>(spec,
                           new LessThanOrEqualSpecification<OglasUsluge, int>(
                               o => o.MinBudzet, maxBudzet.Value));

            if (minBudzet.HasValue && maxBudzet.HasValue)
                spec = new AndSpecification<OglasUsluge>(spec,
                           new BudzеtSpecification(
                               minBudzet.Value,
                               maxBudzet.Value));

            var sortiranje = filteri.SortiranjeUsluge
                ?? SortiranjeOglasaUsluge.MinBudzet_Desc;

            spec = SortiranjeHelper.ApplyUslugeSortiranje(spec, sortiranje);

            return spec;

        }
        // Verzija 1: TUNING 1 – prekid provjere čim je rezultat poznat (logički iskazi)
        public ISpecification<OglasUsluge>? NapraviUslugeSpec1(FilterPretrageDto filteri)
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
                var rijeci = filteri.KljucneRijeci.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var iskoristene = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                int brojRijeci = 0;

                foreach (var rijec in rijeci)
                {
                    if (rijec.Length < MinDuzinaRijeci || !iskoristene.Add(rijec))
                        continue;

                    var kljuc = new OrSpecification<OglasUsluge>(
                        new KljucneRijeciOpisOglasaSpecification<OglasUsluge>(rijec),
                        new KljucneRijeciNaslovOglasaSpecification<OglasUsluge>(rijec));
                    spec = new AndSpecification<OglasUsluge>(spec, kljuc);

                    brojRijeci++;
                    if (brojRijeci == MaxBrojRijeci)
                        break;
                }
            }

            int? minBudzet = filteri.MinBudzet;
            int? maxBudzet = filteri.MaxBudzet;
            if (minBudzet > maxBudzet)
                (minBudzet, maxBudzet) = (maxBudzet, minBudzet);

            // TUNING 1 (prekid provjere čim je rezultat poznat): tri slučaja budžeta se međusobno
            // isključuju, pa se umjesto tri nezavisna if-a (do 6 provjera HasValue) koristi
            // ugniježđeni if / else, koji odluči nakon najviše 2 provjere
            if (minBudzet.HasValue)
            {
                if (maxBudzet.HasValue)
                    spec = new AndSpecification<OglasUsluge>(spec,
                               new BudzеtSpecification(minBudzet.Value, maxBudzet.Value));
                else
                    spec = new AndSpecification<OglasUsluge>(spec,
                               new GreaterThanOrEqualSpecification<OglasUsluge, int>(
                                   o => o.MaxBudzet, minBudzet.Value));
            }
            else if (maxBudzet.HasValue)
            {
                spec = new AndSpecification<OglasUsluge>(spec,
                           new LessThanOrEqualSpecification<OglasUsluge, int>(
                               o => o.MinBudzet, maxBudzet.Value));
            }

            var sortiranje = filteri.SortiranjeUsluge
                ?? SortiranjeOglasaUsluge.MinBudzet_Desc;

            spec = SortiranjeHelper.ApplyUslugeSortiranje(spec, sortiranje);

            return spec;
        }
        // Verzija 2: V1 + TUNING 2 – lazy evaluacija i tuning stringova
        public ISpecification<OglasUsluge>? NapraviUslugeSpec2(FilterPretrageDto filteri)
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
                // TUNING 2 (lazy evaluacija + tuning stringova): umjesto split, koji odmah pravi niz
                // i string za sve riječi, riječi se čitaju jedna po jedna, 
                string tekst = filteri.KljucneRijeci;
                var iskoristene = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                int brojRijeci = 0;
                int pocetak = 0;

                while (pocetak < tekst.Length)
                {
                    int kraj = tekst.IndexOf(' ', pocetak);
                    if (kraj < 0)
                        kraj = tekst.Length;

                    int duzina = kraj - pocetak;
                    if (duzina >= MinDuzinaRijeci)
                    {
                        string rijec = tekst.Substring(pocetak, duzina);
                        if (iskoristene.Add(rijec))
                        {
                            var kljuc = new OrSpecification<OglasUsluge>(
                                new KljucneRijeciOpisOglasaSpecification<OglasUsluge>(rijec),
                                new KljucneRijeciNaslovOglasaSpecification<OglasUsluge>(rijec));
                            spec = new AndSpecification<OglasUsluge>(spec, kljuc);

                            brojRijeci++;
                            if (brojRijeci == MaxBrojRijeci)
                                break;
                        }
                    }

                    pocetak = kraj + 1;
                }
            }

            int? minBudzet = filteri.MinBudzet;
            int? maxBudzet = filteri.MaxBudzet;
            if (minBudzet > maxBudzet)
                (minBudzet, maxBudzet) = (maxBudzet, minBudzet);

            // TUNING 1 (prekid provjere čim je rezultat poznat): tri slučaja budžeta se međusobno
            // isključuju, pa se umjesto tri nezavisna if-a (do 6 provjera HasValue) koristi
            // ugniježđeni if / else, koji odluči nakon najviše 2 provjere.
            if (minBudzet.HasValue)
            {
                if (maxBudzet.HasValue)
                    spec = new AndSpecification<OglasUsluge>(spec,
                               new BudzеtSpecification(minBudzet.Value, maxBudzet.Value));
                else
                    spec = new AndSpecification<OglasUsluge>(spec,
                               new GreaterThanOrEqualSpecification<OglasUsluge, int>(
                                   o => o.MaxBudzet, minBudzet.Value));
            }
            else if (maxBudzet.HasValue)
            {
                spec = new AndSpecification<OglasUsluge>(spec,
                           new LessThanOrEqualSpecification<OglasUsluge, int>(
                               o => o.MinBudzet, maxBudzet.Value));
            }

            var sortiranje = filteri.SortiranjeUsluge
                ?? SortiranjeOglasaUsluge.MinBudzet_Desc;

            spec = SortiranjeHelper.ApplyUslugeSortiranje(spec, sortiranje);

            return spec;
        }
        // Verzija 3: V2 + TUNING 3 – sentinel vrijednost u pretrazi duplikata (bez HashSet)
        public ISpecification<OglasUsluge>? NapraviUslugeSpec3(FilterPretrageDto filteri)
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
                string tekst = filteri.KljucneRijeci;
                // TUNING 3 (sentinel vrijednost): umjesto HashSet-a (alokacija tabele, računanje hash-a)
                // iskorištene riječi se čuvaju u malom nizu. Pri pretrazi se tražena riječ prvo upiše
                // na prvo slobodno mjesto (sentinel), pa petlja pretrage ima samo jedan test
                // (jednakost) umjesto dva (jednakost i kraj niza).
                var iskoristene = new string[MaxBrojRijeci];
                int brojRijeci = 0;
                int pocetak = 0;

                while (pocetak < tekst.Length)
                {
                    int kraj = tekst.IndexOf(' ', pocetak);
                    if (kraj < 0)
                        kraj = tekst.Length;

                    int duzina = kraj - pocetak;
                    if (duzina >= MinDuzinaRijeci)
                    {
                        string rijec = tekst.Substring(pocetak, duzina);

                        iskoristene[brojRijeci] = rijec;          // sentinel na prvom slobodnom mjestu
                        int j = 0;
                        while (!string.Equals(iskoristene[j], rijec, StringComparison.OrdinalIgnoreCase))
                            j++;

                        if (j == brojRijeci)                      // pronađen tek sentinel -> nova riječ
                        {
                            var kljuc = new OrSpecification<OglasUsluge>(
                                new KljucneRijeciOpisOglasaSpecification<OglasUsluge>(rijec),
                                new KljucneRijeciNaslovOglasaSpecification<OglasUsluge>(rijec));
                            spec = new AndSpecification<OglasUsluge>(spec, kljuc);

                            brojRijeci++;
                            if (brojRijeci == MaxBrojRijeci)
                                break;
                        }
                    }

                    pocetak = kraj + 1;
                }
            }

            int? minBudzet = filteri.MinBudzet;
            int? maxBudzet = filteri.MaxBudzet;
            if (minBudzet > maxBudzet)
                (minBudzet, maxBudzet) = (maxBudzet, minBudzet);

            // TUNING 1 (prekid provjere čim je rezultat poznat): tri slučaja budžeta se međusobno
            // isključuju, pa se umjesto tri nezavisna if-a (do 6 provjera HasValue) koristi
            // ugniježđeni if / else, koji odluči nakon najviše 2 provjere.
            if (minBudzet.HasValue)
            {
                if (maxBudzet.HasValue)
                    spec = new AndSpecification<OglasUsluge>(spec,
                               new BudzеtSpecification(minBudzet.Value, maxBudzet.Value));
                else
                    spec = new AndSpecification<OglasUsluge>(spec,
                               new GreaterThanOrEqualSpecification<OglasUsluge, int>(
                                   o => o.MaxBudzet, minBudzet.Value));
            }
            else if (maxBudzet.HasValue)
            {
                spec = new AndSpecification<OglasUsluge>(spec,
                           new LessThanOrEqualSpecification<OglasUsluge, int>(
                               o => o.MinBudzet, maxBudzet.Value));
            }

            var sortiranje = filteri.SortiranjeUsluge
                ?? SortiranjeOglasaUsluge.MinBudzet_Desc;

            spec = SortiranjeHelper.ApplyUslugeSortiranje(spec, sortiranje);

            return spec;
        }
        // REFAKTORING 
        // refaktoring ovo je kopija verzije 3
        private const string TabOglasiZaPopravke = "Oglasi za popravke";

        public ISpecification<OglasUsluge>? NapraviUslugeSpec4(FilterPretrageDto filteri)
        {
            if (filteri.AktivniTab != TabOglasiZaPopravke) return null;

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
                string tekst = filteri.KljucneRijeci;
                // TUNING 3 (sentinel vrijednost): umjesto HashSet-a (alokacija tabele, računanje hash-a)
                // iskorištene riječi se čuvaju u malom nizu. Pri pretrazi se tražena riječ prvo upiše
                // na prvo slobodno mjesto (sentinel), pa petlja pretrage ima samo jedan test
                // (jednakost) umjesto dva (jednakost i kraj niza).
                var iskoristene = new string[MaxBrojRijeci];
                int brojRijeci = 0;
                int pocetak = 0;

                while (pocetak < tekst.Length)
                {
                    int kraj = tekst.IndexOf(' ', pocetak);
                    if (kraj < 0)
                        kraj = tekst.Length;

                    int duzina = kraj - pocetak;
                    if (duzina >= MinDuzinaRijeci)
                    {
                        string rijec = tekst.Substring(pocetak, duzina);

                        iskoristene[brojRijeci] = rijec;          // sentinel na prvom slobodnom mjestu
                        if (!VecIskoristena(iskoristene, brojRijeci, rijec))
                        {
                            var kljuc = new OrSpecification<OglasUsluge>(
                                new KljucneRijeciOpisOglasaSpecification<OglasUsluge>(rijec),
                                new KljucneRijeciNaslovOglasaSpecification<OglasUsluge>(rijec));
                            spec = new AndSpecification<OglasUsluge>(spec, kljuc);

                            brojRijeci++;
                            if (brojRijeci == MaxBrojRijeci)
                                break;
                        }
                    }

                    pocetak = kraj + 1;
                }
            }

            int? minBudzet = filteri.MinBudzet;
            int? maxBudzet = filteri.MaxBudzet;
            if (minBudzet > maxBudzet)
                (minBudzet, maxBudzet) = (maxBudzet, minBudzet);

            // TUNING 1 (prekid provjere čim je rezultat poznat): tri slučaja budžeta se međusobno
            // isključuju, pa se umjesto tri nezavisna if-a (do 6 provjera HasValue) koristi
            // ugniježđeni if / else, koji odluči nakon najviše 2 provjere.
            if (minBudzet.HasValue)
            {
                if (maxBudzet.HasValue)
                    spec = new AndSpecification<OglasUsluge>(spec,
                               new BudzеtSpecification(minBudzet.Value, maxBudzet.Value));
                else
                    spec = new AndSpecification<OglasUsluge>(spec,
                               new GreaterThanOrEqualSpecification<OglasUsluge, int>(
                                   o => o.MaxBudzet, minBudzet.Value));
            }
            else if (maxBudzet.HasValue)
            {
                spec = new AndSpecification<OglasUsluge>(spec,
                           new LessThanOrEqualSpecification<OglasUsluge, int>(
                               o => o.MinBudzet, maxBudzet.Value));
            }

            var sortiranje = filteri.SortiranjeUsluge
                ?? SortiranjeOglasaUsluge.MinBudzet_Desc;

            spec = SortiranjeHelper.ApplyUslugeSortiranje(spec, sortiranje);

            return spec;
        }

        // Da li je riječ već iskorištena među prvih brojIskoristenih riječi.
        // Pretpostavlja da je riječ upisana na mjesto brojIskoristenih (sentinel),
        // pa petlja pretrage ima samo jedan test (jednakost).
        private static bool VecIskoristena(string[] iskoristene, int brojIskoristenih, string rijec)
        {
            int indeks = 0;
            while (!string.Equals(iskoristene[indeks], rijec, StringComparison.OrdinalIgnoreCase))
                indeks++;

            return indeks < brojIskoristenih;
        }

    }
}
