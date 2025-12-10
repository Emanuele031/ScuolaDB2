using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        List<T> GetAll();
        T GetId(int id);
    }
}
