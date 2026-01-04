using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Interfaces
{
    public interface IUnitOfWork:IDisposable
    {
        IStockRepository Stocks { get; }
       ICommentRepository Comments { get; }

        Task<int> Save();
    }
}
