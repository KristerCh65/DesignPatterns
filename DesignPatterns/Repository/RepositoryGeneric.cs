using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Repository
{
    public class RepositoryGeneric<T> : IRepositoryGeneric<T> where T : class
    {
        private readonly DesignPatterns.Models.DesignPatternsContext _context;
        private readonly DbSet<T> _dbSet;
        public RepositoryGeneric(DesignPatterns.Models.DesignPatternsContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        // This class is intentionally left empty as a placeholder for a generic repository implementation.
        // You can implement generic methods for CRUD operations here if needed.
        public void Add(T entity) => _dbSet.Add(entity);

        public void Delete(int id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        public IEnumerable<T> GetAll() => _dbSet.ToList();

        public T GetById(int id) => _dbSet.Find(id);

        public void Save() => _context.SaveChanges();

        public void Update(T entity)
        {
            var existingEntity = _dbSet.Find(entity);
            if (existingEntity != null)
            {
                _dbSet.Attach(entity);
                _context.Entry(entity).State = EntityState.Modified;
            }
        }
    }
}
