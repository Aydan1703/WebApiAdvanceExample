using System.Linq.Expressions;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.DAL.Repositories.Abstract
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllCategoryAsync(Expression<Func<Category,bool>>?filter=null,params Expression<Func<Category, string>>[]includes);
        Task<List<Category>> GetPaginatedAsync(int page,int size,Expression<Func<Category,bool>>?filter=null,params Expression<Func<Category, string>>[]includes);
        Task<Category> Get(Expression<Func<Category, bool>> filter);
        Task AddCategoryAsync(Category category);
        void DeleteCategory (Guid id);
        void UpdateCategory(Category category);
        Task SaveAsync();
        Task GetAllPaginatedAsync(int page, int size, object value);
    }
}
