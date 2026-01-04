using Microsoft.EntityFrameworkCore;
using StockMarket_SocialMediaPlatform.Data;
using StockMarket_SocialMediaPlatform.Interfaces;
using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Repositories
{
    public class CommentRepository : GenericRepository<Comment>, ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public CommentRepository(ApplicationDbContext context):base(context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Comment>> GetCommentsByStockId(int id = 0)
        {
           return  await _context.Comments.Where(x=>x.StockId == id || id == 0).ToListAsync();
        }
    }
}
