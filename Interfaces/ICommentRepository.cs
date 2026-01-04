using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Interfaces
{
    public interface ICommentRepository :IGenericRepository<Comment>
    {
        Task<IEnumerable<Comment>> GetCommentsByStockId(int id);
    }
}
