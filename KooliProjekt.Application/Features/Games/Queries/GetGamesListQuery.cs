using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Prediction.Queries;
using KooliProjekt.Application.Features.Teams.Queries;

namespace KooliProjekt.Application.Features.Games.Queries
{
    public class GetGamesListQuery : IRequest<OperationResult<PagedResult<GameDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Data.Round? Round { get; set; }
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }
        public int? MinHomeTeamGoals { get; set; }
        public int? MaxHomeTeamGoals { get; set; }
        public int? MinAwayTeamGoals { get; set; }
        public int? MaxAwayTeamGoals { get; set; }
        public bool? IsStarted { get; set; }
        public bool? HasScore { get; set; }
    }

    public class GetGamesListQueryHandler : IRequestHandler<GetGamesListQuery, OperationResult<PagedResult<GameDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetGamesListQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<GameDto>>> Handle(GetGamesListQuery request, CancellationToken cancellationToken)
        {
            if (request.Page <= 0 || request.PageSize <= 0 ||
                (request.StartFrom.HasValue && request.StartTo.HasValue && request.StartFrom > request.StartTo) ||
                (request.MinHomeTeamGoals.HasValue && request.MaxHomeTeamGoals.HasValue && request.MinHomeTeamGoals > request.MaxHomeTeamGoals) ||
                (request.MinAwayTeamGoals.HasValue && request.MaxAwayTeamGoals.HasValue && request.MinAwayTeamGoals > request.MaxAwayTeamGoals))
            {
                return OperationResult<PagedResult<GameDto>>.Success(PagedResult<GameDto>.Empty(request.Page, request.PageSize));
            }

            var query = _unitOfWork.Games.Get();
            if (request.Round.HasValue)
            {
                query = query.Where(game => game.Round == request.Round.Value);
            }
            if (request.StartFrom.HasValue)
            {
                query = query.Where(game => game.StartTime >= request.StartFrom.Value);
            }
            if (request.StartTo.HasValue)
            {
                query = query.Where(game => game.StartTime <= request.StartTo.Value);
            }
            if (request.MinHomeTeamGoals.HasValue)
            {
                query = query.Where(game => game.HomeTeamGoals >= request.MinHomeTeamGoals.Value);
            }
            if (request.MaxHomeTeamGoals.HasValue)
            {
                query = query.Where(game => game.HomeTeamGoals <= request.MaxHomeTeamGoals.Value);
            }
            if (request.MinAwayTeamGoals.HasValue)
            {
                query = query.Where(game => game.AwayTeamGoals >= request.MinAwayTeamGoals.Value);
            }
            if (request.MaxAwayTeamGoals.HasValue)
            {
                query = query.Where(game => game.AwayTeamGoals <= request.MaxAwayTeamGoals.Value);
            }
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
            var pagedEntities = await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken);

            var pagedResultDto = new PagedResult<GameDto>
            {
                PageIndex = pagedEntities.PageIndex,
                PageSize = pagedEntities.PageSize,
                TotalCount = pagedEntities.TotalCount,
                TotalPages = pagedEntities.TotalPages,
                Results = pagedEntities.Results.Select(x => new GameDto
                {
                    Id = x.Id
                }).ToList()
            };

            return OperationResult<PagedResult<GameDto>>.Success(pagedResultDto);
        }
    }
}