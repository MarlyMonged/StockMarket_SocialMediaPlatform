using System.Linq.Expressions;

namespace StockMarket_SocialMediaPlatform.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);

        Task<T> CreateAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<T> DeleteAsync(int id);

        Task<T> Search(Expression<Func<T, bool>> cretaria, params Expression<Func<T, object>>[] Includes );

        

    }
}
