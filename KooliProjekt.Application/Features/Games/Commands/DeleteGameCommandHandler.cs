using MediatR;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Games.Commands
{
    public class DeleteGameCommandHandler : IRequestHandler<DeleteGameCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteGameCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeleteGameCommand request, CancellationToken cancellationToken)
        {
            var game = await _unitOfWork.Games.GetByIdAsync(request.Id, cancellationToken);
            if (game == null)
            {
                return OperationResult.NotFound("Game not found");
            }

            _unitOfWork.Games.Remove(game);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult.Success();
        }
    }
}