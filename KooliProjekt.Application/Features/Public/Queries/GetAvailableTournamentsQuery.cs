using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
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
    }

    public class GetAvailableTournamentsQueryHandler : IRequestHandler<GetAvailableTournamentsQuery, OperationResult<IReadOnlyList<PublicTournamentDto>>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public GetAvailableTournamentsQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<IReadOnlyList<PublicTournamentDto>>> Handle(GetAvailableTournamentsQuery request, CancellationToken cancellationToken)
        {
            if (!_userProvider.UserId().HasValue)
            {
                return OperationResult<IReadOnlyList<PublicTournamentDto>>.Failure("Authentication is required.");
            }

            var tournaments = await _context.Tournaments
                .Where(tournament => tournament.EndDate >= DateTime.UtcNow)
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
