using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IPredictionRepository : IBaseRepository<Prediction>
    {
    }

    public class PredictionRepository : BaseRepository<Prediction>, IPredictionRepository
    {
        public PredictionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override IQueryable<Prediction> Get()
        {
            return base.Get()
                .Include(prediction => prediction.User)
                .Include(prediction => prediction.Game);
        }
    }
}
