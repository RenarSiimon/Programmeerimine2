using MediatR;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Scoreboards.Commands
{
    public class DeleteScoreboardCommandHandler : IRequestHandler<DeleteScoreboardCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteScoreboardCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeleteScoreboardCommand request, CancellationToken cancellationToken)
        {
            var scoreboard = await _unitOfWork.Scoreboards.GetByIdAsync(request.Id, cancellationToken);
            if (scoreboard == null)
            {
                return OperationResult.NotFound("Scoreboard not found");
            }

            _unitOfWork.Scoreboards.Remove(scoreboard);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult.Success();
        }
    }
}