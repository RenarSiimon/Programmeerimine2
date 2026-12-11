using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Teams.Commands
{
    public class SaveTeamCommandHandler : IRequestHandler<SaveTeamCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveTeamCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveTeamCommand request, CancellationToken cancellationToken)
        {
            Team team;

            if (request.Id == 0)
            {
                team = new Team();
                _unitOfWork.Teams.Add(team);
            }
            else
            {
                team = await _unitOfWork.Teams.GetByIdAsync(request.Id, cancellationToken);
                if (team == null)
                {
                    return OperationResult<int>.NotFound("Team not found");
                }
            }

            team.Name = request.Name;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<int>.Success(team.Id);
        }
    }
}