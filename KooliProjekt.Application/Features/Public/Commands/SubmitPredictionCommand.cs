using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Data.Repositories;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Commands
{
    public class SubmitPredictionCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public int HomeTeamGoals { get; set; }
        public int AwayTeamGoals { get; set; }
    }

    public class SubmitPredictionCommandHandler : IRequestHandler<SubmitPredictionCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public SubmitPredictionCommandHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int>> Handle(SubmitPredictionCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();
            if (!userId.HasValue)
            {
                return OperationResult<int>.Failure("Authentication is required.");
            }

            var game = await _unitOfWork.Games.GetByIdAsync(request.GameId, cancellationToken);
            if (game == null)
            {
                return OperationResult<int>.NotFound("Game not found.");
            }

            if (game.StartTime <= DateTime.UtcNow)
            {
                return OperationResult<int>.Failure("Predictions cannot be changed after the game has started.");
            }

            Data.Prediction prediction;
            if (request.Id == 0)
            {
                if (await _unitOfWork.Predictions.Get().AnyAsync(item => item.UserId == userId.Value && item.GameId == request.GameId, cancellationToken))
                {
                    return OperationResult<int>.Failure("You already have a prediction for this game.");
                }

                prediction = new Data.Prediction
                {
                    UserId = userId.Value,
                    GameId = request.GameId,
                    PredictionTime = DateTime.UtcNow,
                    Points = 0
                };
                _unitOfWork.Predictions.Add(prediction);
            }
            else
            {
                prediction = await _unitOfWork.Predictions.Get().FirstOrDefaultAsync(item => item.Id == request.Id && item.UserId == userId.Value, cancellationToken);
                if (prediction == null)
                {
                    return OperationResult<int>.NotFound("Prediction not found.");
                }

                if (prediction.GameId != request.GameId)
                {
                    return OperationResult<int>.Failure("A prediction cannot be moved to another game.");
                }

                prediction.PredictionTime = DateTime.UtcNow;
            }

            prediction.HomeTeamGoals = request.HomeTeamGoals;
            prediction.AwayTeamGoals = request.AwayTeamGoals;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return OperationResult<int>.Success(prediction.Id);
        }
    }

    public class SubmitPredictionCommandValidator : AbstractValidator<SubmitPredictionCommand>
    {
        public SubmitPredictionCommandValidator()
        {
            RuleFor(command => command.GameId).GreaterThan(0);
            RuleFor(command => command.HomeTeamGoals).GreaterThanOrEqualTo(0);
            RuleFor(command => command.AwayTeamGoals).GreaterThanOrEqualTo(0);
        }
    }
}
