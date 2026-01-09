using WebApiAdvanced.CORE.DAL.Repositories.Concrete.EfCore;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.DAL.Repositories.Abstract;
using WebApiAdvanced.DAL.Repositories.Abstracts;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.DAL.Repositories.Concretes.EfCore
{
    public class EfProductRepository : EfBaseRepository<Product, WebApiAdvancedDbContext>,IProductRepository
    {
        public EfProductRepository(WebApiAdvancedDbContext context) : base(context)
        {

        }
    }
}
