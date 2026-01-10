using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Interface
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(ICollection<T> entities);

        Task<T?> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetPagedAsync(int pageNumber, int pageSize);

        IQueryable<T> GetTableWithInclude(
            params Expression<Func<T, object>>[] includes);

        Task UpdateAsync(T entity);
        Task UpdateRangeAsync(ICollection<T> entities);

        Task DeleteAsync(Guid id);
        Task DeleteRangeAsync(ICollection<T> entities);

        Task<IDbContextTransaction> BeginTransactionAsync();
        Task CommitAsync();
        Task RollBackAsync();

        // Save
        Task SaveChangesAsync();
    }
}