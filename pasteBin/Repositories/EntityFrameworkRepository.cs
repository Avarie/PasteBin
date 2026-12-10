using Microsoft.EntityFrameworkCore;

namespace pasteBin.Repositories
{
    public class EntityFrameworkRepository<T> : IRepository<T> where T : class
    {
        private readonly DbContext _context;

        public EntityFrameworkRepository(DbContext context)
        {
            _context = context;
        }

        protected virtual DbContext Context => _context;

        public virtual DbSet<T> DbSet => Context.Set<T>();

        public virtual IQueryable<T> GetAll()
        {
            return DbSet;
        }

        public virtual T Add(T entity)
        {
            var state = Context.Entry(entity).State;
            if (state != EntityState.Detached && state != EntityState.Deleted)
                return entity;

            DbSet.Add(entity);
            Context.SaveChanges();
            return entity;
        }

        public virtual void Update(T entity)
        {
            Context.Entry(entity).State = EntityState.Modified;
            Context.SaveChanges();
        }

        public virtual void Delete(T? entity)
        {
            if (entity == null) return;
            DbSet.Remove(entity);
            Context.SaveChanges();
        }
    }
}
