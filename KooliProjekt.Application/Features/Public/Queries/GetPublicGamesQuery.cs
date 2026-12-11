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
    public class GetPublicGamesQuery : IRequest<OperationResult<IReadOnlyList<PublicGameDto>>>
    {
    }

    public class GetPublicGamesQueryHandler : IRequestHandler<GetPublicGamesQuery, OperationResult<IReadOnlyList<PublicGameDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public GetPublicGamesQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<IReadOnlyList<PublicGameDto>>> Handle(GetPublicGamesQuery request, CancellationToken cancellationToken)
        {
            if (!_userProvider.UserId().HasValue)
            {
                return OperationResult<IReadOnlyList<PublicGameDto>>.Failure("Authentication is required.");
            }

            var games = await _unitOfWork.Games.Get()
                .OrderBy(game => game.StartTime)
                .Select(game => new PublicGameDto
                {
                    Id = game.Id,
                    Round = game.Round,
                    StartTime = game.StartTime,
                    HomeTeamGoals = game.HomeTeamGoals,
                    AwayTeamGoals = game.AwayTeamGoals
                })
                .ToListAsync(cancellationToken);

            return OperationResult<IReadOnlyList<PublicGameDto>>.Success(games);
        }
    }
}
