using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        IQueryable<TEntity> Get();
        Task<TEntity> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<List<TEntity>> ListAsync(CancellationToken cancellationToken);
        void Add(TEntity entity);
        void Remove(TEntity entity);
    }
}
