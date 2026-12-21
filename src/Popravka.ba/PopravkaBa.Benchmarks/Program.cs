using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Strategies.Implementation;

BenchmarkRunner.Run<SpecBenchmark>();

[MemoryDiagnoser]
public class SpecBenchmark
{
    private readonly AdministratorStrategy s = new();
    private FilterPretrageDto filter = null!;

    // obican = jedna riječ; tezak = oko 200 kratkih i ponovljenih riječi
    [Params("obican", "tezak")]
    public string Ulaz { get; set; } = "obican";

    [GlobalSetup]
    public void Setup()
    {
        filter = new FilterPretrageDto
        {
            AktivniTab = "Izvrsioci usluga",
            KategorijaId = [1],
            Lokacija = [1],
            MinBudzet = 105,
            MaxBudzet = 305,
            FleksibilanBudzet = true,
            MinOcjena = 1,
            MaxOcjena = 5,
            KljucneRijeci = Ulaz == "obican"
                ? "bojler"
                : string.Join(" ", Enumerable.Repeat("a b bojler bojler", 50))
                  + " popravka majstor amar hodzic sarajevo"
        };
    }

    [Benchmark(Baseline = true)] public object? V0() => s.NapraviIzvrsilacUslugeSpec(filter);
    [Benchmark] public object? V1() => s.NapraviIzvrsilacUslugeSpec1(filter);
    [Benchmark] public object? V2() => s.NapraviIzvrsilacUslugeSpec2(filter);
    [Benchmark] public object? V3() => s.NapraviIzvrsilacUslugeSpec3(filter);
}