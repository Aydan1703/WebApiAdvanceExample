using System.Linq.Expressions;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.CORE.DAL.Repositories.Abstract
{
    public interface IBaseRepository<TEntity>
        where TEntity : class,new()
    {
        Task<List<TEntity>> GetAllEntityAsync(Expression<Func<TEntity, bool>> filter = null, params string[] includes);
        //Task<List<Category>> GetPaginatedAsync(int page,int size,Expression<Func<Category,bool>>?filter=null,params Expression<Func<Category, string>>[]includes);
        Task<TEntity> Get(Expression<Func<TEntity, bool>> filter, params string[] includes);
        Task AddEntityAsync(TEntity entity);
        void DeleteEntity(Guid id);
        void UpdateEntity(TEntity entity);
        public Task<List<TEntity>> GetPaginatedAsync(int page, int size, Expression<Func<TEntity, bool>> filter = null, params string[] includes);
    }

}

