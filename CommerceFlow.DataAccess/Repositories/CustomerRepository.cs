using CommerceFlow.DataAccess.Context;
using CommerceFlow.DataAccess.Interfaces;
using CommerceFlow.Entities.Entities;
using Microsoft.EntityFrameworkCore;


namespace CommerceFlow.DataAccess.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository 
    {
        public Customer? GetCustomerByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }
            using var context = new CommerceFlowContext();

            return context.Customers.AsNoTracking().FirstOrDefault(x => x.CustomerEmail == email);
        }
    }
}
