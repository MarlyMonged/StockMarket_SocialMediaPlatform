using Microsoft.EntityFrameworkCore;
using StockMarket_SocialMediaPlatform.Data;
using StockMarket_SocialMediaPlatform.Interfaces;
using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Repositories
{
    public class StockRepository : GenericRepository<Stock>, IStockRepository
    {
        private readonly ApplicationDbContext _context;

        public StockRepository(ApplicationDbContext context):base(context)
        {
            _context = context;
        }
       
        public async Task<IEnumerable<Stock>> GetAllStocksWithCommentsAsync()
        {
            return await _context.Stocks.Include(x=>x.Comments).ToListAsync();
        }

        public async Task<Stock?> GetStockByIdWithCommentsAsync(int id)
        {
            return await _context.Stocks.Include(x => x.Comments).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsExistingStock(int id)
        {
            return await _context.Stocks.AnyAsync(x=>x.Id == id);

        }
    }
}
