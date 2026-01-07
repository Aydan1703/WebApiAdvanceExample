using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.DAL.Repositories.Abstract;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.DAL.Repositories.Concret.EfCore
{
    public class EfCategoryRepository : ICategoryRepository
    {
        private readonly WebApiAdvancedDbContext _context;

        public EfCategoryRepository(WebApiAdvancedDbContext context)
        {
            _context = context;
        }

        public async Task AddCategoryAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
        }
            

        public async Task DeleteCategory(Guid id)
        {
            var category = _context.Categories.Find(id);
            _context.Categories.Remove(category);
        }

        public Task<Category> Get(Expression<Func<Category, bool>> filter,params string[]includes)
        {
            IQueryable<Category> query=GetQuery(includes);
            return query.Where(filter).FirstOrDefaultAsync();
        }
        public Task<List<Category>> GetAllCategoryAsync(Expression<Func<Category, bool>> filter = null, params string[] includes)
        {
            IQueryable<Category> query = GetQuery(includes);
            return filter == null ? query.ToListAsync() : query.Where(filter).ToListAsync();
        }     
        public Task<List<Category>> GetPaginatedAsync(int page, int size, Expression<Func<Category, bool>> filter = null, params string[] includes)
        {
            IQueryable<Category> query = GetQuery(includes);
            return filter == null ? query.Skip((page - 1) * size).Take(size).ToListAsync() : query.Where(filter).Skip((page-1)*size).Take(size).ToListAsync();
        }

        public async Task SaveAsync()
        {

            await _context.SaveChangesAsync();
        }
        public void UpdateCategory(Category category)
        {
           _context.Update(category);
        }

        void ICategoryRepository.DeleteCategory(Guid id)
        {
            throw new NotImplementedException();
        }

        private IQueryable<Category> GetQuery(string[]includes)
        {
            IQueryable<Category> query = _context.Categories;
            foreach (var include in includes)
            {
                query.Include(include);
            }
            return (query);
        }
    }
}
