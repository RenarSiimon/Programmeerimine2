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
    public class GetPublicScoreboardQuery : IRequest<OperationResult<IReadOnlyList<PublicScoreboardDto>>>
    {
    }

    public class GetPublicScoreboardQueryHandler : IRequestHandler<GetPublicScoreboardQuery, OperationResult<IReadOnlyList<PublicScoreboardDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public GetPublicScoreboardQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<IReadOnlyList<PublicScoreboardDto>>> Handle(GetPublicScoreboardQuery request, CancellationToken cancellationToken)
        {
            if (!_userProvider.UserId().HasValue)
            {
                return OperationResult<IReadOnlyList<PublicScoreboardDto>>.Failure("Authentication is required.");
            }

            var scoreboard = await _unitOfWork.Scoreboards.Get()
                .OrderBy(score => score.Place)
                .Select(score => new PublicScoreboardDto
                {
                    Id = score.Id,
                    Place = score.Place,
                    Points = score.Points
                })
                .ToListAsync(cancellationToken);

            return OperationResult<IReadOnlyList<PublicScoreboardDto>>.Success(scoreboard);
        }
    }
}
