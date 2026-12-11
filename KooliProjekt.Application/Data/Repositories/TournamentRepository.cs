namespace KooliProjekt.Application.Data.Repositories
{
    public interface ITournamentRepository : IBaseRepository<Tournament>
    {
    }

    public class TournamentRepository : BaseRepository<Tournament>, ITournamentRepository
    {
        public TournamentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
