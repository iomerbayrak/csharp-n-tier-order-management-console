using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.DataAccess.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        void Insert(T entity);
        void Update(T entity);
        void Delete(T entity);
        List<T> GetAll();
        T? GetById(int id);

    }
}
 