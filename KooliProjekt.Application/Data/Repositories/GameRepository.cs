namespace KooliProjekt.Application.Data.Repositories
{
    public interface IGameRepository : IBaseRepository<Game>
    {
    }

    public class GameRepository : BaseRepository<Game>, IGameRepository
    {
        public GameRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
