using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;

namespace SalanAutomobila.Services
{
    public class AutomobilService : Repository<Automobil>
    {
        public AutomobilService(AutomobileDbContext context) : base(context) { }

        public override async Task<IEnumerable<Automobil>> GetActiveAsync()
        {
            return await _dbSet.Include(a => a.Marka)
                              .Include(a => a.Model)
                              .Include(a => a.PoslovneInformacije)
                              .Where(a => a.IsActive)
                              .ToListAsync();
        }

        public override async Task<Automobil?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(a => a.Marka)
                              .Include(a => a.Model)
                              .Include(a => a.PoslovneInformacije)
                              .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Automobil>> GetAvailableForSaleAsync()
        {
            return await _dbSet.Include(a => a.Marka)
                              .Include(a => a.Model)
                              .Include(a => a.PoslovneInformacije)
                              .Where(a => a.IsActive && (a.PoslovneInformacije == null || !a.PoslovneInformacije.Prodato))
                              .ToListAsync();
        }

        public async Task<bool> IsIdentifikacioniBrojUniqueAsync(string identifikacioniBroj, int? excludeId = null)
        {
            var query = _dbSet.Where(a => a.IdentifikacioniBroj == identifikacioniBroj && a.IsActive);
            if (excludeId.HasValue)
            {
                query = query.Where(a => a.Id != excludeId.Value);
            }
            return !await query.AnyAsync();
        }
    }
}
