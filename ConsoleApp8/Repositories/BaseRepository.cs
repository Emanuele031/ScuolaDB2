using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp8.Data;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp8.Repositories
{
    

    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly ScuolaDbContext _db;

        public BaseRepository(ScuolaDbContext db)
        {
            _db = db;
        }

        public void Add(T entity)
        {
            _db.Set<T>().Add(entity);
            _db.SaveChanges();
        }

        public void Update(T entity)
        {
            _db.Set<T>().Update(entity);
            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            
            var entityToDelete = _db.Set<T>().Find(id);
            if (entityToDelete != null)
            {
                _db.Set<T>().Remove(entityToDelete);
                _db.SaveChanges();
            }
        }

        public List<T> GetAll() => _db.Set<T>().ToList();

        public T GetId(int id) => _db.Set<T>().Find(id);
    }
}
