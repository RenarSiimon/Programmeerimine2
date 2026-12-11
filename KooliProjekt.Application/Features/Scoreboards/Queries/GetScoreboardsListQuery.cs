using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Prediction.Queries;
using KooliProjekt.Application.Features.Teams.Queries;

namespace KooliProjekt.Application.Features.Scoreboards.Queries
{
    public class GetScoreboardsListQuery : IRequest<OperationResult<PagedResult<ScoreboardDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? MinPlace { get; set; }
        public int? MaxPlace { get; set; }
        public int? MinPoints { get; set; }
        public int? MaxPoints { get; set; }
        public bool? HasPoints { get; set; }
    }

    public class GetScoreboardsListQueryHandler : IRequestHandler<GetScoreboardsListQuery, OperationResult<PagedResult<ScoreboardDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetScoreboardsListQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ScoreboardDto>>> Handle(GetScoreboardsListQuery request, CancellationToken cancellationToken)
        {
            if (request.Page <= 0 || request.PageSize <= 0 ||
                (request.MinPlace.HasValue && request.MaxPlace.HasValue && request.MinPlace > request.MaxPlace) ||
                (request.MinPoints.HasValue && request.MaxPoints.HasValue && request.MinPoints > request.MaxPoints))
            {
                return OperationResult<PagedResult<ScoreboardDto>>.Success(PagedResult<ScoreboardDto>.Empty(request.Page, request.PageSize));
            }

            var query = _unitOfWork.Scoreboards.Get();
            if (request.MinPlace.HasValue) query = query.Where(score => score.Place >= request.MinPlace.Value);
            if (request.MaxPlace.HasValue) query = query.Where(score => score.Place <= request.MaxPlace.Value);
            if (request.MinPoints.HasValue) query = query.Where(score => score.Points >= request.MinPoints.Value);
            if (request.MaxPoints.HasValue) query = query.Where(score => score.Points <= request.MaxPoints.Value);
            if (request.HasPoints.HasValue)
            {
                query = request.HasPoints.Value
                    ? query.Where(score => score.Points > 0)
                    : query.Where(score => score.Points == 0);
            }
            var pagedEntities = await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken);

            var pagedResultDto = new PagedResult<ScoreboardDto>
            {
                PageIndex = pagedEntities.PageIndex,
                PageSize = pagedEntities.PageSize,
                TotalCount = pagedEntities.TotalCount,
                TotalPages = pagedEntities.TotalPages,
                Results = pagedEntities.Results.Select(x => new ScoreboardDto
                {
                    Id = x.Id,
                    Place = x.Place,
                    Points = x.Points
                }).ToList()
            };

            return OperationResult<PagedResult<ScoreboardDto>>.Success(pagedResultDto);
        }
    }
}