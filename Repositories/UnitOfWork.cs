using StockMarket_SocialMediaPlatform.Data;
using StockMarket_SocialMediaPlatform.Interfaces;
using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IStockRepository Stocks {  get; private set; }
        public ICommentRepository Comments { get; private set; }

       

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Stocks = new StockRepository(_context);
            Comments = new CommentRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public Task<int> Save()
        {
          return _context.SaveChangesAsync();
        }
    }
}
