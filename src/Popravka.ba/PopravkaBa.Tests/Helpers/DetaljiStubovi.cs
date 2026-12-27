using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PopravkaBa.Application.DTOs;
using PopravkaBa.Application.Services.Interface;
using PopravkaBa.Domain.Enums;
using PopravkaBa.Domain.Models;
using PopravkaBa.Web.Controllers;

namespace PopravkaBa.Tests.Helpers
{
    // Ručno pisani zamjenski objekti (stubovi) za OglasUslugeController.Detalji
    public class Scenarij
    {
        public OglasUsluge? Oglas;
        public decimal? Prosjek = 100m;
        public string? KorisnikId = "gost";
        public string[] Uloge = Array.Empty<string>();
        public bool MozeRecenziju = true;

        public OglasUslugeController Kontroler()
        {
            var claims = Uloge.Select(u => new Claim(ClaimTypes.Role, u));
            var c = new OglasUslugeController(new FasadaStub(this), null!, new UserManagerStub(this),
                new PonudaStub(this), new RecenzijaStub(this), null!, null!);
            c.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) }
            };
            return c;
        }

        public static OglasUsluge NapraviOglas(int brojPonuda, int? cijena = 120,
            Status status = Status.Aktivan, Status statusPonude = Status.NaCekanju) => new()
        {
            OglasID = 1, Naslov = "Krecenje", Opis = "Stan", VlasnikOglasaID = "vlasnik", StatusOglasa = status,
            Kategorije = new List<OglasKategorija> { new() { KategorijaID = 1, Kategorija = new Kategorija { Naziv = "Moler" } } },
            Ponude = Enumerable.Range(1, brojPonuda).Select(i => new PonudaUsluge
            {
                ID = i, IzvrsilacID = "m" + i, Cijena = cijena, StatusPonude = statusPonude
            }).ToList()
        };
    }

    public class PrazanStore : IUserStore<ApplicationUser>
    {
        public Task<IdentityResult> CreateAsync(ApplicationUser u, CancellationToken t) => throw new NotImplementedException();
        public Task<IdentityResult> DeleteAsync(ApplicationUser u, CancellationToken t) => throw new NotImplementedException();
        public Task<ApplicationUser?> FindByIdAsync(string id, CancellationToken t) => throw new NotImplementedException();
        public Task<ApplicationUser?> FindByNameAsync(string n, CancellationToken t) => throw new NotImplementedException();
        public Task<string?> GetNormalizedUserNameAsync(ApplicationUser u, CancellationToken t) => throw new NotImplementedException();
        public Task<string> GetUserIdAsync(ApplicationUser u, CancellationToken t) => throw new NotImplementedException();
        public Task<string?> GetUserNameAsync(ApplicationUser u, CancellationToken t) => throw new NotImplementedException();
        public Task SetNormalizedUserNameAsync(ApplicationUser u, string? n, CancellationToken t) => throw new NotImplementedException();
        public Task SetUserNameAsync(ApplicationUser u, string? n, CancellationToken t) => throw new NotImplementedException();
        public Task<IdentityResult> UpdateAsync(ApplicationUser u, CancellationToken t) => throw new NotImplementedException();
        public void Dispose() { }
    }

    public class UserManagerStub : UserManager<ApplicationUser>
    {
        private readonly Scenarij _s;
        public UserManagerStub(Scenarij s) : base(new PrazanStore(), null!, null!, null!, null!, null!, null!, null!, null!) => _s = s;
        public override string? GetUserId(ClaimsPrincipal principal) => _s.KorisnikId;
        public override Task<ApplicationUser?> FindByIdAsync(string userId) => Task.FromResult<ApplicationUser?>(null);
    }

    public class FasadaStub : IOglasUslugeFacade
    {
        private readonly Scenarij _s;
        public FasadaStub(Scenarij s) => _s = s;
        public Task<OglasUsluge?> DajOglasPoId(int id) => Task.FromResult(_s.Oglas);
        public Task<IEnumerable<OglasUsluge>> DajSveOglase() => throw new NotImplementedException();
        public Task<IEnumerable<OglasUsluge>> PronadjiOglase(string p, int? l) => throw new NotImplementedException();
        public Task<IEnumerable<Kategorija>> DajSveKategorije() => throw new NotImplementedException();
        public Task<int> ObjaviOglas(ObjaviOglasUslugeDto d, string v) => throw new NotImplementedException();
        public Task UrediOglas(UrediOglasUslugeDto d) => throw new NotImplementedException();
        public Task ObrisiOglas(int id) => throw new NotImplementedException();
        public Task<int> DajBrojZavrsenihAsync() => throw new NotImplementedException();
    }

    public class PonudaStub : IPonudaUslugeService
    {
        private readonly Scenarij _s;
        public PonudaStub(Scenarij s) => _s = s;
        public Task<decimal?> DajProsjekCijenePoKategorijama(IEnumerable<int> ids) => Task.FromResult(_s.Prosjek);
        public Task<IEnumerable<PonudaUsluge>> DajSvePonude() => throw new NotImplementedException();
        public Task<IEnumerable<PonudaUsluge>> DajSvePonudeOglasa(int i) => throw new NotImplementedException();
        public Task<IEnumerable<PonudaUsluge>> DajSvePonudeIzvrsioca(string i) => throw new NotImplementedException();
        public Task<PonudaUsluge?> DajPonuduPoId(int i) => throw new NotImplementedException();
        public Task PosaljiPonudu(KreirajPonudaUslugeDto d, string i) => throw new NotImplementedException();
        public Task PrihvatiPonudu(int i) => throw new NotImplementedException();
        public Task OdbijPonudu(int i) => throw new NotImplementedException();
        public Task ZavrsiPosao(int i, string k) => throw new NotImplementedException();
        public Task ObrisiPonudu(int i) => throw new NotImplementedException();
    }

    public class RecenzijaStub : IRecenzijaService
    {
        private readonly Scenarij _s;
        public RecenzijaStub(Scenarij s) => _s = s;
        public Task<bool> MozeOstavitiRecenziju(string k, string i) => Task.FromResult(_s.MozeRecenziju);
        public Task<IEnumerable<Recenzija>> DajSveRecenzije() => throw new NotImplementedException();
        public Task<IEnumerable<Recenzija>> DajRecenzijePoId(string i) => throw new NotImplementedException();
        public Task<IEnumerable<Recenzija>> DajRecenzijeKlijenta(string i) => throw new NotImplementedException();
        public Task<IEnumerable<Recenzija>> DajPrijavljeneRecenzije() => throw new NotImplementedException();
        public Task<Recenzija?> DajRecenzijuPoId(int i) => throw new NotImplementedException();
        public Task ObjaviRecenziju(KreirajRecenzijuDto d, string k) => throw new NotImplementedException();
        public Task PrijaviRecenziju(PrijaviRecenzijuDto d) => throw new NotImplementedException();
        public Task ObrisiRecenziju(int i) => throw new NotImplementedException();
        public Task OdbaciPrijavu(int i) => throw new NotImplementedException();
    }
}
