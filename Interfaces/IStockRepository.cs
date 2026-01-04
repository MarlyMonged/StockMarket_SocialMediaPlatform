using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Interfaces
{
    public interface IStockRepository:IGenericRepository<Stock>
    {
        Task<IEnumerable<Stock>> GetAllStocksWithCommentsAsync();
        Task<Stock?> GetStockByIdWithCommentsAsync(int id);

        Task<bool> IsExistingStock(int id);
      
    }
}
