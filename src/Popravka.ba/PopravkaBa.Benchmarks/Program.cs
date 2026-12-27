using System.Diagnostics;
using System.Runtime.InteropServices;
using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Implementation;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Specifications.Interface;

// Mjerenje vremena i alocirane memorije za sve verzije metode NapraviRadnoMjestoSpec (Ahmed Delić).
// Pokretanje iz foldera projekta: dotnet run -c Release
namespace PopravkaBa.Benchmarks
{
    public static class Program
    {
        private delegate ISpecification<OglasRadnoMjesto>? Metoda(FilterPretrageDto filter);

        private const string NazivMetode = "NapraviRadnoMjestoSpec";
        private const int BrojPonavljanja = 5;

        private static ISpecification<OglasRadnoMjesto>? _rezultat; // da JIT ne izbaci pozive kao nepotrebne

        public static void Main()
        {
#if DEBUG
            Console.WriteLine("UPOZORENJE: pokrenuto u Debug modu, koristiti: dotnet run -c Release");
#endif
            var verzije = PronadjiVerzije();

            Console.WriteLine($"{RuntimeInformation.FrameworkDescription}, {RuntimeInformation.OSDescription}, {Environment.ProcessorCount} log. procesora");
            Izmjeri("Mali ulaz (3 kategorije, 2 lokacije)", NapraviFilter([1, 2, 3], [1, 2]), 200_000, verzije);
            Izmjeri("Veliki ulaz (po 1000 ID-eva)", NapraviFilter(SlucajniIdevi(42), SlucajniIdevi(43)), 5_000, verzije);
        }

        // Pronalazi NapraviRadnoMjestoSpec, NapraviRadnoMjestoSpec1, NapraviRadnoMjestoSpec2, ...
        private static List<(string Naziv, Metoda Poziv)> PronadjiVerzije()
        {
            var strategija = new AdministratorStrategy();
            return typeof(AdministratorStrategy).GetMethods()
                .Where(m => m.Name.StartsWith(NazivMetode))
                .OrderBy(m => m.Name)
                .Select(m => ("V" + (m.Name == NazivMetode ? "0" : m.Name[NazivMetode.Length..]), m.CreateDelegate<Metoda>(strategija)))
                .ToList();
        }

        private static FilterPretrageDto NapraviFilter(List<int> kategorije, List<int> lokacije) => new()
        {
            AktivniTab = "Oglasi za posao",
            KategorijaId = kategorije,
            Lokacija = lokacije,
            KljucneRijeci = "električar",
            GodineIskustva = 2,
            TipZaposlenja = VrstaZaposlenja.PunoRadnoVrijeme,
            MinBudzet = 1000,
            SortiranjeRadnoMjesto = SortiranjeOglasaRadnoMjesto.MaxPrihod_Desc
        };

        // 1000 ID-eva iz raspona -50..500: ima i duplih i nevalidnih; fiksni seed daje iste podatke svaki put
        private static List<int> SlucajniIdevi(int seed)
        {
            var random = new Random(seed);
            return Enumerable.Range(0, 1000).Select(_ => random.Next(-50, 501)).ToList();
        }

        private static void Izmjeri(string naziv, FilterPretrageDto filter, int brojPoziva, List<(string Naziv, Metoda Poziv)> verzije)
        {
            // Zagrijavanje (JIT) prije mjerenja
            for (int runda = 0; runda < 3; runda++)
            {
                foreach (var (_, poziv) in verzije)
                    IzmjeriJednom(poziv, filter, brojPoziva / 2);
                Thread.Sleep(300);
            }

            var vremena = verzije.ToDictionary(v => v.Naziv, _ => new List<double>());
            var memorija = new Dictionary<string, double>();
            for (int ponavljanje = 0; ponavljanje < BrojPonavljanja; ponavljanje++)
            {
                foreach (var (verzija, poziv) in verzije)
                {
                    var (us, bajtova) = IzmjeriJednom(poziv, filter, brojPoziva);
                    vremena[verzija].Add(us);
                    memorija[verzija] = bajtova;
                }
            }

            double osnova = vremena[verzije[0].Naziv].Average();
            Console.WriteLine();
            Console.WriteLine($"{naziv}: {brojPoziva} poziva x {BrojPonavljanja} ponavljanja");
            Console.WriteLine("| Verzija | Prosjek (us) | Min-Max (us) | Promjena vs V0 | Alocirano (B) |");
            Console.WriteLine("| :--- | ---: | ---: | ---: | ---: |");
            foreach (var (verzija, _) in verzije)
            {
                var v = vremena[verzija];
                Console.WriteLine($"| {verzija} | {v.Average():F2} | {v.Min():F2}-{v.Max():F2} | {(v.Average() / osnova - 1) * 100:+0.0;-0.0;0.0} % | {memorija[verzija]:F0} |");
            }
        }

        private static (double Mikrosekundi, double Bajtova) IzmjeriJednom(Metoda poziv, FilterPretrageDto filter, int brojPoziva)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            long memorijaPrije = GC.GetAllocatedBytesForCurrentThread();
            var stoperica = Stopwatch.StartNew();
            for (int i = 0; i < brojPoziva; i++)
                _rezultat = poziv(filter);
            stoperica.Stop();
            long memorijaPoslije = GC.GetAllocatedBytesForCurrentThread();
            return (stoperica.Elapsed.TotalMicroseconds / brojPoziva, (memorijaPoslije - memorijaPrije) / (double)brojPoziva);
        }
    }
}
