using MediatR;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Prediction.Commands
{
    public class DeletePredictionCommandHandler : IRequestHandler<DeletePredictionCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeletePredictionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeletePredictionCommand request, CancellationToken cancellationToken)
        {
            var prediction = await _unitOfWork.Predictions.GetByIdAsync(request.Id, cancellationToken);
            if (prediction == null)
            {
                return OperationResult.NotFound("Prediction not found");
            }

            _unitOfWork.Predictions.Remove(prediction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult.Success();
        }
    }
}