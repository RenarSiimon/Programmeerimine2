using MediatR;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Teams.Commands
{
    public class DeleteTeamCommandHandlers : IRequestHandler<DeleteTeamCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTeamCommandHandlers(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
        {
            var team = await _unitOfWork.Teams.GetByIdAsync(request.Id, cancellationToken);
            if (team == null)
            {
                return OperationResult.NotFound("Team not found");
            }

            _unitOfWork.Teams.Remove(team);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult.Success();
        }
    }
}