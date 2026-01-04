using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using StockMarket_SocialMediaPlatform.Data;
using StockMarket_SocialMediaPlatform.Interfaces;
using System.Linq.Expressions;

namespace StockMarket_SocialMediaPlatform.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext Context)
        {
            _context = Context;
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }
        public async Task<T> Search(Expression<Func<T, bool>> cretaria, params Expression<Func<T, object>>[] Includes)
        {
            IQueryable<T> query = _context.Set<T>().AsQueryable();

            if(Includes != null)
            {
                foreach(var include in Includes)
                    query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(cretaria);
        }
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task<T> CreateAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
           
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);

            return entity;
        }

        public async Task<T> DeleteAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);

             _context.Set<T>().Remove(entity!);
          

            return entity!;
        }

       
    }
}
