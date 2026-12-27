using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PopravkaBa.Tests.Helpers;
using PopravkaBa.Web.Controllers;

public static class Mjerenje
{
    public static async Task Main()
    {
        var verzije = new (string Ime, Func<OglasUslugeController, Task<IActionResult>> M)[]
        {
            ("V0", c => c.Detalji(1)), ("V1", c => c.Detalji1(1)), ("V2", c => c.Detalji2(1)),
            ("V3", c => c.Detalji3(1)), ("V4", c => c.Detalji4(1))
        };
        Console.WriteLine($".NET {Environment.Version}, {Environment.ProcessorCount} logičkih procesora");
        foreach (var (ponuda, poziva) in new[] { (10, 100_000), (1000, 2_000) })
        {
            var kontroler = new Scenarij { Oglas = Scenarij.NapraviOglas(ponuda) }.Kontroler();
            Console.WriteLine($"\n### {ponuda} ponuda, {poziva} poziva, prosjek 5 mjerenja");
            Console.WriteLine("| Verzija | ns po pozivu | Promjena vs V0 (%) | Alocirano (B) |");
            Console.WriteLine("|---|---|---|---|");
            double osnova = 0;
            foreach (var (ime, m) in verzije)
            {
                for (int i = 0; i < poziva / 2; i++) await m(kontroler); // zagrijavanje
                double ns = 0, bajta = 0;
                for (int r = 0; r < 5; r++)
                {
                    GC.Collect();
                    long prije = GC.GetAllocatedBytesForCurrentThread();
                    var sw = Stopwatch.StartNew();
                    for (int i = 0; i < poziva; i++) await m(kontroler);
                    sw.Stop();
                    bajta += (GC.GetAllocatedBytesForCurrentThread() - prije) / (double)poziva / 5;
                    ns += sw.Elapsed.TotalMilliseconds * 1_000_000 / poziva / 5;
                }
                if (ime == "V0") osnova = ns;
                Console.WriteLine($"| {ime} | {ns:F0} | {(ns - osnova) / osnova * 100:F1} | {bajta:F0} |");
            }
        }
    }
}
