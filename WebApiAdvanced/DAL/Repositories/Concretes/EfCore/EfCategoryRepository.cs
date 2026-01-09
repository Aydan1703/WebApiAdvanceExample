using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;
using WebApiAdvanced.CORE.DAL.Repositories.Concrete.EfCore;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.DAL.Repositories.Abstract;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.DAL.Repositories.Concret.EfCore
{
    public class EfCategoryRepository : EfBaseRepository<Category, WebApiAdvancedDbContext>, ICategoryRepository
    {
        public EfCategoryRepository(WebApiAdvancedDbContext context) : base(context)
        {
        }

        public Category GetById(int id)
        {
            throw new NotImplementedException();
        }
        //private readonly WebApiAdvancedDbContext _context;

        //public EfCategoryRepository(WebApiAdvancedDbContext context)
        //{
        //    _context = context;
        //}

        //public async Task AddCategoryAsync(Category category)
        //{
        //    await _context.Categories.AddAsync(category);
        //}
        //public async Task<Category> Get(Expression<Func<Category, bool>> filter,params string[]includes)
        //{
        //    IQueryable<Category> query=GetQuery(includes);
        //    return await query.Where(filter).FirstOrDefaultAsync();
        //}

        //public async Task<List<Category>> GetAllCategoryAsync(Expression<Func<Category, bool>> filter = null, params string[] includes)
        //{
        //    IQueryable<Category> query = GetQuery(includes);
        //    return filter == null ? await query.ToListAsync() : await query.Where(filter).ToListAsync();
        //}

        //public async Task<List<Category>> GetPaginatedAsync(int page, int size, Expression<Func<Category, bool>> filter = null, params string[] includes)
        //{
        //    IQueryable<Category> query = GetQuery(includes);
        //    return filter == null ? await query.Skip((page - 1) * size).Take(size).ToListAsync() : await query.Where(filter).Skip((page-1)*size).Take(size).ToListAsync();
        //}

        //public async Task SaveAsync()
        //{

        //    await _context.SaveChangesAsync();
        //}
        //public void UpdateCategory(Category category)
        //{
        //   _context.Update(category);
        //}

        //public void DeleteCategory(Guid id)
        //{
        //    var category = _context.Categories.Find(id);
        //    _context.Categories.Remove(category);
        //}


        //private IQueryable<Category> GetQuery(string[]includes)
        //{
        //    IQueryable<Category> query = _context.Categories;
        //    foreach (var include in includes)
        //    {
        //        query.Include(include);
        //    }
        //    return (query);
        //}

    }
}
