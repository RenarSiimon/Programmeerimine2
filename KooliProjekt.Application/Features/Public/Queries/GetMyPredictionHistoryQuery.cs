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
    public class GetMyPredictionHistoryQuery : IRequest<OperationResult<IReadOnlyList<PublicPredictionDto>>>
    {
        public int? GameId { get; set; }
        public DateTime? PredictionFrom { get; set; }
        public DateTime? PredictionTo { get; set; }
        public int? MinPoints { get; set; }
        public int? MaxPoints { get; set; }
    }

    public class GetMyPredictionHistoryQueryHandler : IRequestHandler<GetMyPredictionHistoryQuery, OperationResult<IReadOnlyList<PublicPredictionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public GetMyPredictionHistoryQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<IReadOnlyList<PublicPredictionDto>>> Handle(GetMyPredictionHistoryQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();
            if (!userId.HasValue)
            {
                return OperationResult<IReadOnlyList<PublicPredictionDto>>.Failure("Authentication is required.");
            }

            if ((request.PredictionFrom.HasValue && request.PredictionTo.HasValue && request.PredictionFrom > request.PredictionTo) ||
                (request.MinPoints.HasValue && request.MaxPoints.HasValue && request.MinPoints > request.MaxPoints))
            {
                return OperationResult<IReadOnlyList<PublicPredictionDto>>.Success(Array.Empty<PublicPredictionDto>());
            }

            var query = _unitOfWork.Predictions.Get()
                .Where(prediction => prediction.UserId == userId.Value);
            if (request.GameId.HasValue) query = query.Where(prediction => prediction.GameId == request.GameId.Value);
            if (request.PredictionFrom.HasValue) query = query.Where(prediction => prediction.PredictionTime >= request.PredictionFrom.Value);
            if (request.PredictionTo.HasValue) query = query.Where(prediction => prediction.PredictionTime <= request.PredictionTo.Value);
            if (request.MinPoints.HasValue) query = query.Where(prediction => prediction.Points >= request.MinPoints.Value);
            if (request.MaxPoints.HasValue) query = query.Where(prediction => prediction.Points <= request.MaxPoints.Value);

            var predictions = await query
                .OrderByDescending(prediction => prediction.PredictionTime)
                .Select(prediction => new PublicPredictionDto
                {
                    Id = prediction.Id,
                    GameId = prediction.GameId,
                    PredictionTime = prediction.PredictionTime,
                    HomeTeamGoals = prediction.HomeTeamGoals,
                    AwayTeamGoals = prediction.AwayTeamGoals,
                    Points = prediction.Points
                })
                .ToListAsync(cancellationToken);

            return OperationResult<IReadOnlyList<PublicPredictionDto>>.Success(predictions);
        }
    }
}
