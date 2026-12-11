using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Queries
{
    public class GetPublicGamesQuery : IRequest<OperationResult<IReadOnlyList<PublicGameDto>>>
    {
        public int? GameId { get; set; }
        public Data.Round? Round { get; set; }
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }
        public bool? IsStarted { get; set; }
        public bool? HasScore { get; set; }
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

            if ((request.StartFrom.HasValue && request.StartTo.HasValue && request.StartFrom > request.StartTo) ||
                (request.IsStarted == true && request.HasScore == false))
            {
                return OperationResult<IReadOnlyList<PublicGameDto>>.Success(Array.Empty<PublicGameDto>());
            }

            var query = _unitOfWork.Games.Get();
            if (request.GameId.HasValue) query = query.Where(game => game.Id == request.GameId.Value);
            if (request.Round.HasValue) query = query.Where(game => game.Round == request.Round.Value);
            if (request.StartFrom.HasValue) query = query.Where(game => game.StartTime >= request.StartFrom.Value);
            if (request.StartTo.HasValue) query = query.Where(game => game.StartTime <= request.StartTo.Value);
            if (request.IsStarted.HasValue)
            {
                query = request.IsStarted.Value
                    ? query.Where(game => game.StartTime <= DateTime.UtcNow)
                    : query.Where(game => game.StartTime > DateTime.UtcNow);
            }
            if (request.HasScore.HasValue)
            {
                query = request.HasScore.Value
                    ? query.Where(game => game.HomeTeamGoals != 0 || game.AwayTeamGoals != 0)
                    : query.Where(game => game.HomeTeamGoals == 0 && game.AwayTeamGoals == 0);
            }

            var games = await query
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
