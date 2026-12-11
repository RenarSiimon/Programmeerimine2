using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Prediction.Queries;
using KooliProjekt.Application.Features.Teams.Queries;

namespace KooliProjekt.Application.Features.Users.Queries
{
    public class GetUsersListQuery : IRequest<OperationResult<PagedResult<UserDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Username { get; set; }
        public string Email { get; set; }
        public int? MinId { get; set; }
        public int? MaxId { get; set; }
        public bool? IsAdmin { get; set; }
        public bool? HasEmail { get; set; }
    }

    public class GetUsersListQueryHandler : IRequestHandler<GetUsersListQuery, OperationResult<PagedResult<UserDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUsersListQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<UserDto>>> Handle(GetUsersListQuery request, CancellationToken cancellationToken)
        {
            if (request.Page <= 0 || request.PageSize <= 0 ||
                (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId))
            {
                return OperationResult<PagedResult<UserDto>>.Success(PagedResult<UserDto>.Empty(request.Page, request.PageSize));
            }

            var query = _unitOfWork.Users.Get();
            if (!string.IsNullOrWhiteSpace(request.Username)) query = query.Where(user => user.Username.Contains(request.Username));
            if (!string.IsNullOrWhiteSpace(request.Email)) query = query.Where(user => user.Email.Contains(request.Email));
            if (request.MinId.HasValue) query = query.Where(user => user.Id >= request.MinId.Value);
            if (request.MaxId.HasValue) query = query.Where(user => user.Id <= request.MaxId.Value);
            if (request.IsAdmin.HasValue) query = query.Where(user => user.IsAdmin == request.IsAdmin.Value);
            if (request.HasEmail.HasValue)
            {
                query = request.HasEmail.Value
                    ? query.Where(user => user.Email != null && user.Email != "")
                    : query.Where(user => user.Email == null || user.Email == "");
            }
            var pagedEntities = await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken);

            var pagedResultDto = new PagedResult<UserDto>
            {
                PageIndex = pagedEntities.PageIndex,
                PageSize = pagedEntities.PageSize,
                TotalCount = pagedEntities.TotalCount,
                TotalPages = pagedEntities.TotalPages,
                Results = pagedEntities.Results.Select(x => new UserDto
                {
                    Id = x.Id,
                    Username = x.Username,
                    Email = x.Email
                }).ToList()
            };

            return OperationResult<PagedResult<UserDto>>.Success(pagedResultDto);
        }
    }
}