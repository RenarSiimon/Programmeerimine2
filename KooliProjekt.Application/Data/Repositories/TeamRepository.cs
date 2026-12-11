namespace KooliProjekt.Application.Data.Repositories
{
    public interface ITeamRepository : IBaseRepository<Team>
    {
    }

    public class TeamRepository : BaseRepository<Team>, ITeamRepository
    {
        public TeamRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
