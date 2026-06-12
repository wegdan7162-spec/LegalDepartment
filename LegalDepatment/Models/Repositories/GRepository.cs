using LegalDepatment.Models.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LegalDepatment.Models.Repositories
{
    public class GRepository<T> : IGRepository<T> where T : class
    {

        private readonly ApplicationDbContext _context;
        private DbSet<T> _dbSet = null;
        public GRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public void Insert(T entity)
        {
            _dbSet.Add(entity);
        }
        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
        public void Update(T entity)
        {
            //_dbSet.Update(entity);

            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public IQueryable<T> GetAll(bool tracking = false)
        {
            return tracking ? _dbSet : _dbSet.AsNoTracking();
        }
        public IQueryable<T> GetWhere(Expression<Func<T, bool>> filter, bool tracking = false)
        {
            return tracking ? _dbSet.Where(filter) : _dbSet.Where(filter).AsNoTracking();
        }
        public async Task<T> GetByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public IQueryable<T> Include(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            foreach (Expression<Func<T, object>> include in includes)
                query = query.Include(include);

            return query.AsNoTracking();
        }

    }

}
