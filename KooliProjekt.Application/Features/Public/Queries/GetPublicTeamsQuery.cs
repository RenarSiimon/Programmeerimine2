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
    public class GetPublicTeamsQuery : IRequest<OperationResult<IReadOnlyList<PublicTeamDto>>>
    {
        public int? TeamId { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public bool? HasCountry { get; set; }
    }

    public class GetPublicTeamsQueryHandler : IRequestHandler<GetPublicTeamsQuery, OperationResult<IReadOnlyList<PublicTeamDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public GetPublicTeamsQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<IReadOnlyList<PublicTeamDto>>> Handle(GetPublicTeamsQuery request, CancellationToken cancellationToken)
        {
            if (!_userProvider.UserId().HasValue)
            {
                return OperationResult<IReadOnlyList<PublicTeamDto>>.Failure("Authentication is required.");
            }

            if (request.HasCountry == false && !string.IsNullOrWhiteSpace(request.Country))
            {
                return OperationResult<IReadOnlyList<PublicTeamDto>>.Success(Array.Empty<PublicTeamDto>());
            }

            var query = _unitOfWork.Teams.Get();
            if (request.TeamId.HasValue) query = query.Where(team => team.Id == request.TeamId.Value);
            if (!string.IsNullOrWhiteSpace(request.Name)) query = query.Where(team => team.Name.Contains(request.Name));
            if (!string.IsNullOrWhiteSpace(request.Country)) query = query.Where(team => team.Country.Contains(request.Country));
            if (request.HasCountry.HasValue)
            {
                query = request.HasCountry.Value
                    ? query.Where(team => team.Country != null && team.Country != "")
                    : query.Where(team => team.Country == null || team.Country == "");
            }

            var teams = await query
                .OrderBy(team => team.Name)
                .Select(team => new PublicTeamDto
                {
                    Id = team.Id,
                    Name = team.Name,
                    Country = team.Country
                })
                .ToListAsync(cancellationToken);

            return OperationResult<IReadOnlyList<PublicTeamDto>>.Success(teams);
        }
    }
}
