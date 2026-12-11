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
    public class GetPublicScoreboardQuery : IRequest<OperationResult<IReadOnlyList<PublicScoreboardDto>>>
    {
        public int? MinPlace { get; set; }
        public int? MaxPlace { get; set; }
        public int? MinPoints { get; set; }
        public int? MaxPoints { get; set; }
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

            if ((request.MinPlace.HasValue && request.MaxPlace.HasValue && request.MinPlace > request.MaxPlace) ||
                (request.MinPoints.HasValue && request.MaxPoints.HasValue && request.MinPoints > request.MaxPoints))
            {
                return OperationResult<IReadOnlyList<PublicScoreboardDto>>.Success(Array.Empty<PublicScoreboardDto>());
            }

            var query = _unitOfWork.Scoreboards.Get();
            if (request.MinPlace.HasValue) query = query.Where(score => score.Place >= request.MinPlace.Value);
            if (request.MaxPlace.HasValue) query = query.Where(score => score.Place <= request.MaxPlace.Value);
            if (request.MinPoints.HasValue) query = query.Where(score => score.Points >= request.MinPoints.Value);
            if (request.MaxPoints.HasValue) query = query.Where(score => score.Points <= request.MaxPoints.Value);

            var scoreboard = await query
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
