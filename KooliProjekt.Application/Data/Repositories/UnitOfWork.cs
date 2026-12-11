using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(
            ApplicationDbContext context,
            IScoreboardRepository scoreboards,
            IGameRepository games,
            IPredictionRepository predictions,
            ITeamRepository teams,
            ITournamentRepository tournaments,
            IUserRepository users)
        {
            _context = context;
            Scoreboards = scoreboards;
            Games = games;
            Predictions = predictions;
            Teams = teams;
            Tournaments = tournaments;
            Users = users;
        }

        public IScoreboardRepository Scoreboards { get; }
        public IGameRepository Games { get; }
        public IPredictionRepository Predictions { get; }
        public ITeamRepository Teams { get; }
        public ITournamentRepository Tournaments { get; }
        public IUserRepository Users { get; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
