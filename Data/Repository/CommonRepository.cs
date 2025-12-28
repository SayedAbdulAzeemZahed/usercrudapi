using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace UserCrudApi.Data.Repository
{
    public class CommonRepository<T> : IUserCommonRepository<T> where T : class
    {
        private readonly UserDBContext _dbContext;
        private DbSet<T> _dbSet;
        public CommonRepository(UserDBContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }

        public async Task<T> CreateAsync(T dbRecord)
        {
            _dbContext.Add(dbRecord);
            await _dbContext.SaveChangesAsync();
            return dbRecord;
        }

        public async Task<bool> DeleteAsync(T dbRecord)
        {

            _dbSet.Remove(dbRecord);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<List<T>> GetAllsAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<List<T>> GetAllByFilterAsync(Expression<Func<T , bool>> filter , bool useNoTracking = false)
        {
            if ( useNoTracking )
                return await _dbSet.AsNoTracking().Where(filter).ToListAsync();
            else
                return await _dbSet.Where(filter).ToListAsync();

        }
        public async Task<T> GetAsync(Expression<Func<T , bool>> filter)
        {
            return await _dbSet.FirstOrDefaultAsync(filter);
        }

        //public async Task<T> GetByUserNameAsync(Expression<Func<T , bool>> filter)
        //{
        //    return await _dbSet.FirstOrDefaultAsync(filter);
        //}


        public async Task<T> UpdateAsync(T dbRecord)
        {
            _dbContext.Update(dbRecord);
            await _dbContext.SaveChangesAsync();
            return dbRecord;
        }
    }
}
