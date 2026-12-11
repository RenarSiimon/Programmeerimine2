namespace KooliProjekt.Application.Data.Repositories
{
    public interface IScoreboardRepository : IBaseRepository<Scoreboard>
    {
    }

    public class ScoreboardRepository : BaseRepository<Scoreboard>, IScoreboardRepository
    {
        public ScoreboardRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
