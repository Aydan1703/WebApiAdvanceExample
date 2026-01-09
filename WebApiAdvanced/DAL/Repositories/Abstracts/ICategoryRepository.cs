using System.Linq.Expressions;
using WebApiAdvanced.CORE.DAL.Repositories.Abstract;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.DAL.Repositories.Abstract
{
    public interface ICategoryRepository:IBaseRepository<Category>
    {
        public Category GetById(int id);
        //    Task<List<Category>> GetAllCategoryAsync(Expression<Func<Category, bool>> filter = null, params string[] includes);
        //    //Task<List<Category>> GetPaginatedAsync(int page,int size,Expression<Func<Category,bool>>?filter=null,params Expression<Func<Category, string>>[]includes);
        //    Task<Category> Get(Expression<Func<Category, bool>> filter, params string[] includes);
        //    Task AddCategoryAsync(Category category);
        //    void DeleteCategory (Guid id);
        //    void UpdateCategory(Category category);
        //    Task SaveAsync();
        //    public Task<List<Category>> GetPaginatedAsync(int page, int size, Expression<Func<Category, bool>> filter = null, params string[] includes);
        //}
    }
}
