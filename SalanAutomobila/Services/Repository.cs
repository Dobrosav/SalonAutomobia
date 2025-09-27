using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using System.Linq.Expressions;

namespace SalanAutomobila.Services
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AutomobileDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(AutomobileDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<IEnumerable<T>> GetActiveAsync()
        {
            var activeProperty = typeof(T).GetProperty("IsActive");
            if (activeProperty != null)
            {
                return await _dbSet.Where(e => EF.Property<bool>(e, "IsActive")).ToListAsync();
            }
            return await GetAllAsync();
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public virtual async Task UpdateAsync(T entity)
        {
            // Clear all tracked entities to avoid any conflicts
            ClearTrackedEntities();

            // Attach and mark as modified
            _context.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;

            await Task.CompletedTask;
        }

        private void DetachExistingEntity(T entity)
        {
            var entityId = GetEntityId(entity);
            var existingEntry = _context.ChangeTracker.Entries<T>()
                .FirstOrDefault(e => GetEntityId(e.Entity) == entityId);

            if (existingEntry != null)
            {
                existingEntry.State = EntityState.Detached;
            }
        }

        private int GetEntityId(T entity)
        {
            var idProperty = typeof(T).GetProperty("Id");
            if (idProperty != null)
            {
                var value = idProperty.GetValue(entity);
                if (value != null)
                {
                    return (int)value;
                }
            }
            throw new InvalidOperationException($"Entity {typeof(T).Name} does not have an Id property or Id is null");
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                var activeProperty = typeof(T).GetProperty("IsActive");
                if (activeProperty != null && activeProperty.PropertyType == typeof(bool))
                {
                    activeProperty.SetValue(entity, false);
                    await UpdateAsync(entity);
                }
                else
                {
                    _dbSet.Remove(entity);
                }
            }
        }

        public virtual async Task<IEnumerable<T>> SearchAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public virtual async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        // Helper metoda za clearing tracked entities
        public void ClearTrackedEntities()
        {
            _context.ChangeTracker.Clear();
        }
    }
}
