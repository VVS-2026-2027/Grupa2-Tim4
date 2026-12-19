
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
    public class VerifikacijaFirmePerformanceTests
    {
        [TestMethod]
        [TestCategory("Performance")]
        public void ObradiZahtjevAsync_MjerenjePerformansi()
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

            // Zagrijavanje
            for (int i = 0; i < zagrijavanje; i++)
            {
                zahtjev.PodnesiVerifikaciju();

                servis.ObradiZahtjevAsync(1, true)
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

                var rezultat = servis.ObradiZahtjevAsync(1, true)
                    .GetAwaiter().GetResult();

                long vrijemePoslije = Stopwatch.GetTimestamp();

                long memorijaPoslije =
                    GC.GetAllocatedBytesForCurrentThread();

                ukupniTicks += vrijemePoslije - vrijemePrije;

                ukupnaMemorija +=
                    memorijaPoslije - memorijaPrije;

                Assert.IsNotNull(rezultat);

                repo.Invocations.Clear();
            }

            double ukupnoMs =
                (double)ukupniTicks / Stopwatch.Frequency * 1000;

            double prosjecnoVrijeme =
                ukupnoMs * 1000 / iteracije;

            double prosjecnaMemorija =
                (double)ukupnaMemorija / iteracije;

            Console.WriteLine("==============================");
            Console.WriteLine("CODE TUNING - PERFORMANCE");
            Console.WriteLine("==============================");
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
