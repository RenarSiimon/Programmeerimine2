namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
    }

    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
