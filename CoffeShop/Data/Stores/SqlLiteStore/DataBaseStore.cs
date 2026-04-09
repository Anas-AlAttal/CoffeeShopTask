using CoffeShop.Data.Core;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CoffeShop.Data.Stores.SqlLiteStore
{
    public class DataBaseStore : IDataStore 
    {
        private readonly ApplicationDbContext _dbContext;

        public DataBaseStore(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<T> Add<T>(T data) where T : class, IEntity<int>
        {
            
            await _dbContext.Set<T>().AddAsync(data);
            await _dbContext.SaveChangesAsync();
            return data;

        }
        public async Task Delete<T>(T data) where T: class
        {
            _dbContext.Set<T>().Remove(data);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<TEntity> GetData<TEntity, TKey>(TKey key) where TEntity : class, IEntity<TKey>
        {
         var entity = await _dbContext.Set<TEntity>().FindAsync(key);
            //if (entity == null) 
            //    throw new KeyNotFoundException($"Entity with id {key} not found.");

            return entity;
        }
        public async Task<List<T>> GetList<T>(Expression<Func<T,bool>> predicate = null) where T : class
        {
            var query = _dbContext.Set<T>().AsQueryable();

            if (predicate != null)
            query = query.Where(predicate);

            return await query.ToListAsync();
        }
        

        public async Task Update<TEntity, TKey>(TEntity data) where TEntity : class, IEntity<TKey>
        {
           _dbContext.Set<TEntity>().Update(data);
            await _dbContext.SaveChangesAsync();
        }

        

    }
}