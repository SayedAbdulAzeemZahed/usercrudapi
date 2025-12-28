using System.Linq.Expressions;

namespace UserCrudApi.Data.Repository
{
    public interface IUserCommonRepository<T>
    {
        Task<List<T>> GetAllsAsync();
        Task<List<T>> GetAllByFilterAsync(Expression<Func<T , bool>> filter , bool useNoTracking = false);
        Task<T> GetAsync(Expression<Func<T , bool>> filter);
        //Task<T> GetByUserNameAsync(Expression<Func<T , bool>> filter);
        Task<T> CreateAsync(T dbRecord);
        Task<T> UpdateAsync(T dbRecord);
        Task<bool> DeleteAsync(T dbRecord);
    }

}
