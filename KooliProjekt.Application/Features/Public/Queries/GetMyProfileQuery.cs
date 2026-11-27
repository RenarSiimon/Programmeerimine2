using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Queries
{
    public class GetMyProfileQuery : IRequest<OperationResult<PublicUserProfileDto>>
    {
    }

    public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, OperationResult<PublicUserProfileDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public GetMyProfileQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PublicUserProfileDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();
            if (!userId.HasValue)
            {
                return OperationResult<PublicUserProfileDto>.Failure("Authentication is required.");
            }

            var profile = await _context.Users
                .Where(user => user.Id == userId.Value)
                .Select(user => new PublicUserProfileDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email
                })
                .FirstOrDefaultAsync(cancellationToken);

            return profile == null
                ? OperationResult<PublicUserProfileDto>.NotFound("User not found.")
                : OperationResult<PublicUserProfileDto>.Success(profile);
        }
    }
}
