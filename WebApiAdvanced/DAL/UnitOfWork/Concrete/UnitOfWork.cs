using Microsoft.EntityFrameworkCore;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.DAL.Repositories.Abstract;
using WebApiAdvanced.DAL.Repositories.Abstracts;
using WebApiAdvanced.DAL.Repositories.Concret.EfCore;
using WebApiAdvanced.DAL.Repositories.Concretes.EfCore;
using WebApiAdvanced.DAL.UnitOfWork.Abstract;

namespace WebApiAdvanced.DAL.UnitOfWork.Concrete
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly WebApiAdvancedDbContext _context;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;
        public UnitOfWork(WebApiAdvancedDbContext context)
        {
            _context = context;
        }
        //basa dusmedim ki niye burda menimsetme olur
        public ICategoryRepository CategoryRepository =>_categoryRepository?? new EfCategoryRepository(_context) ;

        public IProductRepository ProductRepository => _productRepository??new EfProductRepository(_context);
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
