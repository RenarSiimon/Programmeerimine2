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

namespace KooliProjekt.Application.Features.Teams.Queries
{
    public class GetTeamsListQuery : IRequest<OperationResult<PagedResult<TeamDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Name { get; set; }
        public string Country { get; set; }
        public bool? HasCountry { get; set; }
    }

    public class GetTeamsListQueryHandler : IRequestHandler<GetTeamsListQuery, OperationResult<PagedResult<TeamDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTeamsListQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<TeamDto>>> Handle(GetTeamsListQuery request, CancellationToken cancellationToken)
        {
            if (request.Page <= 0 || request.PageSize <= 0)
            {
                return OperationResult<PagedResult<TeamDto>>.Success(PagedResult<TeamDto>.Empty(request.Page, request.PageSize));
            }

            var query = _unitOfWork.Teams.Get();
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                query = query.Where(team => team.Name.Contains(request.Name));
            }
            if (!string.IsNullOrWhiteSpace(request.Country))
            {
                query = query.Where(team => team.Country.Contains(request.Country));
            }
            if (request.HasCountry.HasValue)
            {
                query = request.HasCountry.Value
                    ? query.Where(team => team.Country != null && team.Country != "")
                    : query.Where(team => team.Country == null || team.Country == "");
            }
            var pagedEntities = await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken);

            var pagedResultDto = new PagedResult<TeamDto>
            {
                PageIndex = pagedEntities.PageIndex,
                PageSize = pagedEntities.PageSize,
                TotalCount = pagedEntities.TotalCount,
                TotalPages = pagedEntities.TotalPages,
                Results = pagedEntities.Results.Select(x => new TeamDto
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToList()
            };

            return OperationResult<PagedResult<TeamDto>>.Success(pagedResultDto);
        }
    }
}