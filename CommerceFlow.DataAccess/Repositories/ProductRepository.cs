using CommerceFlow.DataAccess.Context;
using CommerceFlow.DataAccess.Interfaces;
using CommerceFlow.Entities.Entities;

namespace CommerceFlow.DataAccess.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        

        public List<Product> GetLowStockProducts()
        {
            using var context = new CommerceFlowContext();

            return context.Products.Where(x => x.ProductStock < 10).ToList();
        }
    }
}
