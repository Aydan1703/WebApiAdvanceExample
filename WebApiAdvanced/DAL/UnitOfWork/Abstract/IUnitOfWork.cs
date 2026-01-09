using WebApiAdvanced.DAL.Repositories.Abstract;
using WebApiAdvanced.DAL.Repositories.Abstracts;

namespace WebApiAdvanced.DAL.UnitOfWork.Abstract
{
    public interface IUnitOfWork
    {
        public ICategoryRepository CategoryRepository { get; }
        public IProductRepository ProductRepository { get; }
        Task SaveAsync();

    }
}
