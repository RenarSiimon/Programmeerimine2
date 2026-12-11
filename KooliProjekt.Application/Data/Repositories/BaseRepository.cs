using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        protected readonly ApplicationDbContext Context;
        protected readonly DbSet<TEntity> Entities;

        public BaseRepository(ApplicationDbContext context)
        {
            Context = context;
            Entities = context.Set<TEntity>();
        }

        public virtual IQueryable<TEntity> Get()
        {
            return Entities.AsQueryable();
        }

        public virtual Task<TEntity> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return Entities.FindAsync(new object[] { id }, cancellationToken).AsTask();
        }

        public virtual Task<List<TEntity>> ListAsync(CancellationToken cancellationToken)
        {
            return Get().ToListAsync(cancellationToken);
        }

        public virtual void Add(TEntity entity)
        {
            Entities.Add(entity);
        }

        public virtual void Remove(TEntity entity)
        {
            Entities.Remove(entity);
        }
    }
}
