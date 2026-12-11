using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Queries
{
    public class GetAvailableTournamentsQuery : IRequest<OperationResult<IReadOnlyList<PublicTournamentDto>>>
    {
        public int? TournamentId { get; set; }
        public string Name { get; set; }
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }
        public DateTime? EndFrom { get; set; }
        public DateTime? EndTo { get; set; }
        public bool IncludeUpcomingOnly { get; set; }
    }

    public class GetAvailableTournamentsQueryHandler : IRequestHandler<GetAvailableTournamentsQuery, OperationResult<IReadOnlyList<PublicTournamentDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public GetAvailableTournamentsQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<IReadOnlyList<PublicTournamentDto>>> Handle(GetAvailableTournamentsQuery request, CancellationToken cancellationToken)
        {
            if (!_userProvider.UserId().HasValue)
            {
                return OperationResult<IReadOnlyList<PublicTournamentDto>>.Failure("Authentication is required.");
            }

            if ((request.StartFrom.HasValue && request.StartTo.HasValue && request.StartFrom > request.StartTo) ||
                (request.EndFrom.HasValue && request.EndTo.HasValue && request.EndFrom > request.EndTo))
            {
                return OperationResult<IReadOnlyList<PublicTournamentDto>>.Success(Array.Empty<PublicTournamentDto>());
            }

            var query = _unitOfWork.Tournaments.Get()
                .Where(tournament => tournament.EndDate >= DateTime.UtcNow);
            if (request.TournamentId.HasValue) query = query.Where(tournament => tournament.Id == request.TournamentId.Value);
            if (!string.IsNullOrWhiteSpace(request.Name)) query = query.Where(tournament => tournament.Name.Contains(request.Name));
            if (request.StartFrom.HasValue) query = query.Where(tournament => tournament.StartDate >= request.StartFrom.Value);
            if (request.StartTo.HasValue) query = query.Where(tournament => tournament.StartDate <= request.StartTo.Value);
            if (request.EndFrom.HasValue) query = query.Where(tournament => tournament.EndDate >= request.EndFrom.Value);
            if (request.EndTo.HasValue) query = query.Where(tournament => tournament.EndDate <= request.EndTo.Value);
            if (request.IncludeUpcomingOnly) query = query.Where(tournament => tournament.StartDate > DateTime.UtcNow);

            var tournaments = await query
                .OrderBy(tournament => tournament.StartDate)
                .Select(tournament => new PublicTournamentDto
                {
                    Id = tournament.Id,
                    Name = tournament.Name,
                    StartDate = tournament.StartDate,
                    EndDate = tournament.EndDate
                })
                .ToListAsync(cancellationToken);

            return OperationResult<IReadOnlyList<PublicTournamentDto>>.Success(tournaments);
        }
    }
}
