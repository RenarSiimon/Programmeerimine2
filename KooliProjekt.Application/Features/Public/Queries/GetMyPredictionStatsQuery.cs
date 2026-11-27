using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Queries
{
    public class GetMyPredictionStatsQuery : IRequest<OperationResult<PublicPredictionStatsDto>>
    {
    }

    public class GetMyPredictionStatsQueryHandler : IRequestHandler<GetMyPredictionStatsQuery, OperationResult<PublicPredictionStatsDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public GetMyPredictionStatsQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PublicPredictionStatsDto>> Handle(GetMyPredictionStatsQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();
            if (!userId.HasValue)
            {
                return OperationResult<PublicPredictionStatsDto>.Failure("Authentication is required.");
            }

            var stats = await _context.Predictions
                .Where(prediction => prediction.UserId == userId.Value)
                .GroupBy(_ => 1)
                .Select(group => new PublicPredictionStatsDto
                {
                    PredictionCount = group.Count(),
                    Points = group.Sum(prediction => prediction.Points)
                })
                .FirstOrDefaultAsync(cancellationToken);

            return OperationResult<PublicPredictionStatsDto>.Success(stats ?? new PublicPredictionStatsDto());
        }
    }
}
