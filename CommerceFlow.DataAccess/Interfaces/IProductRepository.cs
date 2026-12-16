using CommerceFlow.Entities.Entities;

namespace CommerceFlow.DataAccess.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        List<Product> GetLowStockProducts();
    }
}
