using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Data;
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
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public DeleteMyPredictionCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteMyPredictionCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();
            if (!userId.HasValue)
            {
                return OperationResult.Failure("Authentication is required.");
            }

            var prediction = await _context.Predictions
                .Include(item => item.Game)
                .FirstOrDefaultAsync(item => item.Id == request.Id && item.UserId == userId.Value, cancellationToken);
            if (prediction == null)
            {
                return OperationResult.NotFound("Prediction not found.");
            }

            if (prediction.Game != null && prediction.Game.StartTime <= System.DateTime.UtcNow)
            {
                return OperationResult.Failure("Predictions cannot be cancelled after the game has started.");
            }

            _context.Predictions.Remove(prediction);
            await _context.SaveChangesAsync(cancellationToken);
            return OperationResult.Success();
        }
    }
}
