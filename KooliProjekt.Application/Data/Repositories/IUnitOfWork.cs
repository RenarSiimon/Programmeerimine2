using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        IScoreboardRepository Scoreboards { get; }
        IGameRepository Games { get; }
        IPredictionRepository Predictions { get; }
        ITeamRepository Teams { get; }
        ITournamentRepository Tournaments { get; }
        IUserRepository Users { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
