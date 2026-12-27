using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Implementation;

namespace PopravkaBa.Benchmarks
{
    [MemoryDiagnoser]
    public class NapraviUslugeSpecBenchmark
    {
        private readonly AdministratorStrategy strategija = new AdministratorStrategy();
        private FilterPretrageDto filter = null!;

        // Dva scenarija: kratka pretraga (3 riječi) i duga pretraga (11 riječi,
        // od toga prekratke riječi i duplikat, pa se petlja prekida na 5. iskorištenoj riječi)
        [Params("Kratka", "Duga")]
        public string Pretraga { get; set; } = "Kratka";

        [GlobalSetup]
        public void Setup()
        {
            filter = new FilterPretrageDto
            {
                AktivniTab = "Oglasi za popravke",
                KategorijaId = new List<int> { 1, 3 },
                Lokacija = new List<int> { 1, 2 },
                KljucneRijeci = Pretraga == "Kratka"
                    ? "slavina cijev kupatilo"
                    : "a slavina Slavina u cijev i bojler kupatilo plocice krecenje voda",
                MinBudzet = 500,
                MaxBudzet = 250
            };
        }

        [Benchmark(Baseline = true)]
        public object? V0_Original() => strategija.NapraviUslugeSpec(filter);

        [Benchmark]
        public object? V1_PrekidProvjere() => strategija.NapraviUslugeSpec1(filter);

        [Benchmark]
        public object? V2_LazyEvaluacija() => strategija.NapraviUslugeSpec2(filter);

        [Benchmark]
        public object? V3_Sentinel() => strategija.NapraviUslugeSpec3(filter);
    }

    public class Program
    {
        public static void Main(string[] args) => BenchmarkRunner.Run<NapraviUslugeSpecBenchmark>();
    }
}