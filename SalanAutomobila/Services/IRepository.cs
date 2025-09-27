using System.Linq.Expressions;

namespace SalanAutomobila.Services
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetActiveAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id); // Logical delete
        Task<IEnumerable<T>> SearchAsync(Expression<Func<T, bool>> predicate);
        Task SaveChangesAsync();
    }
}
