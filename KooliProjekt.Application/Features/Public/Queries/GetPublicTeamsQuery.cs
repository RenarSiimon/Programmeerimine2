using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Queries
{
    public class GetPublicTeamsQuery : IRequest<OperationResult<IReadOnlyList<PublicTeamDto>>>
    {
    }

    public class GetPublicTeamsQueryHandler : IRequestHandler<GetPublicTeamsQuery, OperationResult<IReadOnlyList<PublicTeamDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public GetPublicTeamsQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<IReadOnlyList<PublicTeamDto>>> Handle(GetPublicTeamsQuery request, CancellationToken cancellationToken)
        {
            if (!_userProvider.UserId().HasValue)
            {
                return OperationResult<IReadOnlyList<PublicTeamDto>>.Failure("Authentication is required.");
            }

            var teams = await _unitOfWork.Teams.Get()
                .OrderBy(team => team.Name)
                .Select(team => new PublicTeamDto
                {
                    Id = team.Id,
                    Name = team.Name,
                    Country = team.Country
                })
                .ToListAsync(cancellationToken);

            return OperationResult<IReadOnlyList<PublicTeamDto>>.Success(teams);
        }
    }
}
