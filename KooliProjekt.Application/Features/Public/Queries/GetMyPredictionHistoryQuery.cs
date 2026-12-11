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
    public class GetMyPredictionHistoryQuery : IRequest<OperationResult<IReadOnlyList<PublicPredictionDto>>>
    {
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

            var predictions = await _unitOfWork.Predictions.Get()
                .Where(prediction => prediction.UserId == userId.Value)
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
