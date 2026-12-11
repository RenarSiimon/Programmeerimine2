using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Commands
{
    public class DeleteMyPredictionCommand : IRequest<OperationResult>
    {
        public int Id { get; set; }
    }

    public class DeleteMyPredictionCommandHandler : IRequestHandler<DeleteMyPredictionCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public DeleteMyPredictionCommandHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteMyPredictionCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();
            if (!userId.HasValue)
            {
                return OperationResult.Failure("Authentication is required.");
            }

            var prediction = await _unitOfWork.Predictions.Get()
                .FirstOrDefaultAsync(item => item.Id == request.Id && item.UserId == userId.Value, cancellationToken);
            if (prediction == null)
            {
                return OperationResult.NotFound("Prediction not found.");
            }

            var game = await _unitOfWork.Games.GetByIdAsync(prediction.GameId, cancellationToken);
            if (game != null && game.StartTime <= System.DateTime.UtcNow)
            {
                return OperationResult.Failure("Predictions cannot be cancelled after the game has started.");
            }

            _unitOfWork.Predictions.Remove(prediction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return OperationResult.Success();
        }
    }
}
