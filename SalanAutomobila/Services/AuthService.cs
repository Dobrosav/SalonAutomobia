using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;

namespace SalanAutomobila.Services
{
    public class AuthService
    {
        private readonly AutomobileDbContext _context;
        public static Korisnik? CurrentUser { get; private set; }

        public AuthService(AutomobileDbContext context)
        {
            _context = context;
        }

        public async Task<bool> LoginAsync(string korisnickoIme, string lozinka)
        {
            var korisnik = await _context.Korisnici
                .FirstOrDefaultAsync(k => k.KorisnickoIme == korisnickoIme && k.IsActive);

            if (korisnik != null && BCrypt.Net.BCrypt.Verify(lozinka, korisnik.Lozinka))
            {
                CurrentUser = korisnik;
                return true;
            }

            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public bool IsLoggedIn()
        {
            return CurrentUser != null;
        }

        public void UpdateCurrentUser(Korisnik user)
        {
            CurrentUser = user;
        }

        public async Task<bool> RegisterAsync(Korisnik noviKorisnik, string plainPassword)
        {
            try
            {
                // Check if username or JMBG already exists
                var existing = await _context.Korisnici
                    .AnyAsync(k => k.KorisnickoIme == noviKorisnik.KorisnickoIme || k.JMBG == noviKorisnik.JMBG);

                if (existing)
                {
                    return false;
                }

                // Hash password
                noviKorisnik.Lozinka = BCrypt.Net.BCrypt.HashPassword(plainPassword);

                _context.Korisnici.Add(noviKorisnik);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
