using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;

namespace SalanAutomobila.Services
{
    public class ModelService : Repository<Model>
    {
        public ModelService(AutomobileDbContext context) : base(context) { }

        public override async Task<IEnumerable<Model>> GetActiveAsync()
        {
            return await _dbSet.Include(m => m.Marka)
                              .Where(m => m.IsActive)
                              .ToListAsync();
        }

        public override async Task<Model?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(m => m.Marka)
                              .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Model>> GetModelsByMarkaAsync(int markaId)
        {
            return await _dbSet.Include(m => m.Marka)
                              .Where(m => m.MarkaId == markaId && m.IsActive)
                              .ToListAsync();
        }

        public async Task<bool> IsNazivUniqueAsync(string naziv, int markaId, int? excludeId = null)
        {
            var query = _dbSet.Where(m => m.Naziv == naziv && m.MarkaId == markaId && m.IsActive);
            if (excludeId.HasValue)
            {
                query = query.Where(m => m.Id != excludeId.Value);
            }
            return !await query.AnyAsync();
        }

        public override async Task UpdateAsync(Model entity)
        {
            // Clear tracked entities to avoid conflicts
            ClearTrackedEntities();
            await base.UpdateAsync(entity);
        }
    }
}
