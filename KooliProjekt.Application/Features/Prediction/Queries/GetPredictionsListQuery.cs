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

namespace KooliProjekt.Application.Features.Prediction.Queries
{
    public class GetPredictionsListQuery : IRequest<OperationResult<PagedResult<PredictionDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? UserId { get; set; }
        public int? GameId { get; set; }
        public DateTime? PredictionFrom { get; set; }
        public DateTime? PredictionTo { get; set; }
        public int? MinPoints { get; set; }
        public int? MaxPoints { get; set; }
        public bool? HasPoints { get; set; }
    }

    public class GetPredictionsListQueryHandler : IRequestHandler<GetPredictionsListQuery, OperationResult<PagedResult<PredictionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPredictionsListQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<PredictionDto>>> Handle(GetPredictionsListQuery request, CancellationToken cancellationToken)
        {
            if (request.Page <= 0 || request.PageSize <= 0 ||
                (request.PredictionFrom.HasValue && request.PredictionTo.HasValue && request.PredictionFrom > request.PredictionTo) ||
                (request.MinPoints.HasValue && request.MaxPoints.HasValue && request.MinPoints > request.MaxPoints))
            {
                return OperationResult<PagedResult<PredictionDto>>.Success(PagedResult<PredictionDto>.Empty(request.Page, request.PageSize));
            }

            var query = _unitOfWork.Predictions.Get();
            if (request.UserId.HasValue) query = query.Where(prediction => prediction.UserId == request.UserId.Value);
            if (request.GameId.HasValue) query = query.Where(prediction => prediction.GameId == request.GameId.Value);
            if (request.PredictionFrom.HasValue) query = query.Where(prediction => prediction.PredictionTime >= request.PredictionFrom.Value);
            if (request.PredictionTo.HasValue) query = query.Where(prediction => prediction.PredictionTime <= request.PredictionTo.Value);
            if (request.MinPoints.HasValue) query = query.Where(prediction => prediction.Points >= request.MinPoints.Value);
            if (request.MaxPoints.HasValue) query = query.Where(prediction => prediction.Points <= request.MaxPoints.Value);
            if (request.HasPoints.HasValue)
            {
                query = request.HasPoints.Value
                    ? query.Where(prediction => prediction.Points > 0)
                    : query.Where(prediction => prediction.Points == 0);
            }
            var pagedEntities = await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken);

            var pagedResultDto = new PagedResult<PredictionDto>
            {
                PageIndex = pagedEntities.PageIndex,
                PageSize = pagedEntities.PageSize,
                TotalCount = pagedEntities.TotalCount,
                TotalPages = pagedEntities.TotalPages,
                Results = pagedEntities.Results.Select(x => new PredictionDto
                {
                    Id = x.Id
                }).ToList()
            };

            return OperationResult<PagedResult<PredictionDto>>.Success(pagedResultDto);
        }
    }
}