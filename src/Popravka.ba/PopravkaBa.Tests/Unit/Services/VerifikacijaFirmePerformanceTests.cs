
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PopravkaBa.Application.Services.Implementation;
using PopravkaBa.Domain.Interfaces;
using PopravkaBa.Domain.Models;
using PopravkaBa.Domain.Enums;

namespace PopravkaBa.Tests.Unit.Services
{
    [TestClass]
    [DoNotParallelize]
    public class VerifikacijaFirmePerformanceTests
    {
        [TestMethod]
        [TestCategory("Performance")]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        public void ObradiZahtjevAsync_MjerenjePerformansi(int verzija)
        {
            const int zagrijavanje = 1000;
            const int iteracije = 100000;

            var repo = new Mock<IVerifikacijaFirmeRepository>();
            var storage = new Mock<IFileStorage>();

            var zahtjev = new EmailVerifikacijaFirme
            {
                NazivFirme = "Popravka d.o.o.",
                Rjesenje = "rjesenje.pdf",
                PoreznoUvjerenje = "porezno.pdf",
                OdgovornaOsobaIme = "Amar",
                OdgovornaOsobaPrezime = "Hodzic",
                KontaktTelefon = "061111222",
                Logotip = "logo.png",
                Firma = new Firma()
            };

            var zadatak = Task.FromResult<EmailVerifikacijaFirme?>(zahtjev);

            repo.Setup(r => r.DajPoIdAsync(1))
                .Returns(zadatak);

            repo.Setup(r => r.SacuvajAsync())
                .Returns(Task.CompletedTask);

            var servis = new VerifikacijaFirmeService(
                repo.Object, storage.Object);

            // Izbor verzije metode
            Func<int, bool, Task<EmailVerifikacijaFirme?>> metoda =
                verzija switch
                {
                    0 => servis.ObradiZahtjevAsync0,
                    1 => servis.ObradiZahtjevAsync1,
                    2 => servis.ObradiZahtjevAsync2,
                    3 => servis.ObradiZahtjevAsync3,
                    4 => servis.ObradiZahtjevAsync,
                    _ => throw new ArgumentException("Nepoznata verzija")
                };

            string nazivVerzije = verzija switch
            {
                0 => "BASELINE",
                1 => "CODE TUNING 1",
                2 => "CODE TUNING 2",
                3 => "CODE TUNING 3",
                4 => "REFACTORING",
                _ => "NEPOZNATA VERZIJA"
            };

            // Zagrijavanje
            for (int i = 0; i < zagrijavanje; i++)
            {
                zahtjev.PodnesiVerifikaciju();

                metoda(1, true)
                    .GetAwaiter().GetResult();

                repo.Invocations.Clear();
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long ukupnaMemorija = 0;
            long ukupniTicks = 0;

            // Mjerenje performansi
            for (int i = 0; i < iteracije; i++)
            {
                zahtjev.PodnesiVerifikaciju();

                long memorijaPrije =
                    GC.GetAllocatedBytesForCurrentThread();

                long vrijemePrije = Stopwatch.GetTimestamp();

                var rezultat = metoda(1, true)
                    .GetAwaiter().GetResult();

                long vrijemePoslije = Stopwatch.GetTimestamp();

                long memorijaPoslije =
                    GC.GetAllocatedBytesForCurrentThread();

                ukupniTicks += vrijemePoslije - vrijemePrije;

                ukupnaMemorija +=
                    memorijaPoslije - memorijaPrije;

                Assert.IsNotNull(rezultat);
                Assert.AreSame(zahtjev, rezultat);
                Assert.IsTrue(zahtjev.Firma!.AdminVerificirao);

                repo.Invocations.Clear();
            }

            double ukupnoMs =
                (double)ukupniTicks / Stopwatch.Frequency * 1000;

            double prosjecnoVrijeme =
                ukupnoMs * 1000 / iteracije;

            double prosjecnaMemorija =
                (double)ukupnaMemorija / iteracije;

            Console.WriteLine("==============================");
            Console.WriteLine(nazivVerzije);
            Console.WriteLine("==============================");
            Console.WriteLine($"Verzija: {verzija}");
            Console.WriteLine($"Warm-up: {zagrijavanje}");
            Console.WriteLine($"Broj iteracija: {iteracije}");
            Console.WriteLine($"Ukupno vrijeme: {ukupnoMs:F4} ms");
            Console.WriteLine($"Prosjecno vrijeme: {prosjecnoVrijeme:F4} us");
            Console.WriteLine($"Ukupna memorija: {ukupnaMemorija} B");
            Console.WriteLine($"Prosjecna memorija: {prosjecnaMemorija:F2} B");
            Console.WriteLine("==============================");
        }
    }
}
