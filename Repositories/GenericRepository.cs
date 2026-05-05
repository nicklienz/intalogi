using System;
using intalogi.Data;

namespace intalogi.Repositories
{
    public class GenericRepository<T> (AppDbContext _context)  where T : class
    {
        public void Add(T entity) => _context.Add(entity);
    }
}
