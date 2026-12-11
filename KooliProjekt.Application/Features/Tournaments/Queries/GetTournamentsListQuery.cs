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

namespace KooliProjekt.Application.Features.Tournaments.Queries
{
    public class GetTournamentsListQuery : IRequest<OperationResult<PagedResult<TournamentDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Name { get; set; }
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }
        public DateTime? EndFrom { get; set; }
        public DateTime? EndTo { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsUpcoming { get; set; }
    }

    public class GetTournamentsListQueryHandler : IRequestHandler<GetTournamentsListQuery, OperationResult<PagedResult<TournamentDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTournamentsListQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<TournamentDto>>> Handle(GetTournamentsListQuery request, CancellationToken cancellationToken)
        {
            if (request.Page <= 0 || request.PageSize <= 0 ||
                (request.StartFrom.HasValue && request.StartTo.HasValue && request.StartFrom > request.StartTo) ||
                (request.EndFrom.HasValue && request.EndTo.HasValue && request.EndFrom > request.EndTo) ||
                (request.IsActive == true && request.IsUpcoming == true))
            {
                return OperationResult<PagedResult<TournamentDto>>.Success(PagedResult<TournamentDto>.Empty(request.Page, request.PageSize));
            }

            var query = _unitOfWork.Tournaments.Get();
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                query = query.Where(tournament => tournament.Name.Contains(request.Name));
            }
            if (request.StartFrom.HasValue)
            {
                query = query.Where(tournament => tournament.StartDate >= request.StartFrom.Value);
            }
            if (request.StartTo.HasValue)
            {
                query = query.Where(tournament => tournament.StartDate <= request.StartTo.Value);
            }
            if (request.EndFrom.HasValue)
            {
                query = query.Where(tournament => tournament.EndDate >= request.EndFrom.Value);
            }
            if (request.EndTo.HasValue)
            {
                query = query.Where(tournament => tournament.EndDate <= request.EndTo.Value);
            }
            if (request.IsActive.HasValue)
            {
                query = request.IsActive.Value
                    ? query.Where(tournament => tournament.StartDate <= DateTime.UtcNow && tournament.EndDate >= DateTime.UtcNow)
                    : query.Where(tournament => tournament.StartDate > DateTime.UtcNow || tournament.EndDate < DateTime.UtcNow);
            }
            if (request.IsUpcoming == true)
            {
                query = query.Where(tournament => tournament.StartDate > DateTime.UtcNow);
            }
            var pagedEntities = await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken);

            var pagedResultDto = new PagedResult<TournamentDto>
            {
                PageIndex = pagedEntities.PageIndex,
                PageSize = pagedEntities.PageSize,
                TotalCount = pagedEntities.TotalCount,
                TotalPages = pagedEntities.TotalPages,
                Results = pagedEntities.Results.Select(x => new TournamentDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate
                }).ToList()
            };

            return OperationResult<PagedResult<TournamentDto>>.Success(pagedResultDto);
        }
    }
}