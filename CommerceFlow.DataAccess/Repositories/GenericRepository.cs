using CommerceFlow.DataAccess.Context;
using CommerceFlow.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommerceFlow.DataAccess.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        public void Delete(T entity)
        {
            var context = new CommerceFlowContext();
            context.Set<T>().Remove(entity);
            context.SaveChanges();
        }

        public List<T> GetAll()
        {
            var context = new CommerceFlowContext();
            return context.Set<T>().AsNoTracking().ToList();
        }

        public T? GetById(int id)
        {
            var context = new CommerceFlowContext();
            return context.Set<T>().Find(id);
        }

        public void Insert(T entity)
        {
            var context = new CommerceFlowContext();
            context.Set<T>().Add(entity);
            context.SaveChanges();
        }

        public void Update(T entity)
        {
            var context = new CommerceFlowContext();
            context.Set<T>().Update(entity);
            context.SaveChanges();
        }
    }
}
