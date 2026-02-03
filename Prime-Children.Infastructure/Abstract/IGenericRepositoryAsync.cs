using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Abstract
{
    public interface IGenericRepositoryAsync<T> where T : class
    {
        IQueryable<T> QueryAll();
        IQueryable<T> QueryAllNoTracking();
        Task<T?> GetByIdAsync(int id);

      
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity); 
        Task UpdateRangeAsync(IEnumerable<T> entities);
        Task DeleteAsync(T entity);

       
        Task<int> SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
