using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApiAdvanced.CORE.DAL.Repositories.Abstract;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.CORE.DAL.Repositories.Concrete.EfCore
{
    public abstract class EfBaseRepository<TEntity,TContext>:IBaseRepository<TEntity>
        where TEntity : class,new()
        where TContext:DbContext
    {

        private readonly TContext _context;
        private readonly DbSet<TEntity> _entities;

        public EfBaseRepository(TContext context)
        {
            _context = context;
            _entities = _context.Set<TEntity>();
        }

        public async Task AddEntityAsync(TEntity entity)
        {
            await _entities.AddAsync(entity);
        }
        public async Task<TEntity> Get(Expression<Func<TEntity, bool>> filter, params string[] includes)
        {
            IQueryable<TEntity> query = GetQuery(includes);
            return await query.Where(filter).FirstOrDefaultAsync();
        }

        public async Task<List<TEntity>> GetAllEntityAsync(Expression<Func<TEntity, bool>> filter = null, params string[] includes)
        {
            IQueryable<TEntity> query = GetQuery(includes);
            return filter == null ? await query.ToListAsync() : await query.Where(filter).ToListAsync();
        }

        public async Task<List<TEntity>> GetPaginatedAsync(int page, int size, Expression<Func<TEntity, bool>> filter = null, params string[] includes)
        {
            IQueryable<TEntity> query = GetQuery(includes);
            return filter == null ? await query.Skip((page - 1) * size).Take(size).ToListAsync() : await query.Where(filter).Skip((page - 1) * size).Take(size).ToListAsync();
        }

        public void UpdateEntity(TEntity entity)
        {
            _context.Update(entity);
        }

        public void DeleteEntity(Guid id)
        {
            var category = _entities.Find(id);
            _entities.Remove(category);
        }


        private IQueryable<TEntity> GetQuery(string[] includes)
        {
            IQueryable<TEntity> query = _entities;
            foreach (var include in includes)
            {
                query.Include(include);
            }
            return (query);
        }

    }
}
