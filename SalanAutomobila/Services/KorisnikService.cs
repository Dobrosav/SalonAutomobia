using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;

namespace SalanAutomobila.Services
{
    public class KorisnikService : Repository<Korisnik>
    {
        public KorisnikService(AutomobileDbContext context) : base(context)
        {
        }

        public async Task<Korisnik?> GetByKorisnickoImeAsync(string korisnickoIme)
        {
            return await _dbSet.FirstOrDefaultAsync(k => k.KorisnickoIme == korisnickoIme && k.IsActive);
        }

        public async Task<bool> IsKorisnickoImeUniqueAsync(string korisnickoIme, int? excludeId = null)
        {
            var query = _dbSet.Where(k => k.KorisnickoIme == korisnickoIme && k.IsActive);
            if (excludeId.HasValue)
            {
                query = query.Where(k => k.Id != excludeId.Value);
            }

            return !await query.AnyAsync();
        }

        public async Task<bool> IsJMBGUniqueAsync(string jmbg, int? excludeId = null)
        {
            var query = _dbSet.Where(k => k.JMBG == jmbg && k.IsActive);
            if (excludeId.HasValue)
            {
                query = query.Where(k => k.Id != excludeId.Value);
            }

            return !await query.AnyAsync();
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateKorisnikInfoAsync(int korisnikId, string novoIme, string novoKorisnickoIme, string noviJMBG)
        {
            var korisnik = await GetByIdAsync(korisnikId);
            if (korisnik == null)
            {
                return (false, "Korisnik nije pronađen.");
            }

            // Proveri jedinstvenost korisničkog imena
            if (!await IsKorisnickoImeUniqueAsync(novoKorisnickoIme, korisnikId))
            {
                return (false, "Korisničko ime već postoji.");
            }

            // Proveri jedinstvenost JMBG-a
            if (!await IsJMBGUniqueAsync(noviJMBG, korisnikId))
            {
                return (false, "JMBG već postoji u sistemu.");
            }
            // Ažuriraj podatke
            korisnik.Ime = novoIme;
            korisnik.KorisnickoIme = novoKorisnickoIme;
            korisnik.JMBG = noviJMBG;

            await UpdateAsync(korisnik);
            await SaveChangesAsync();
            return (true, null);
        }
    }
}