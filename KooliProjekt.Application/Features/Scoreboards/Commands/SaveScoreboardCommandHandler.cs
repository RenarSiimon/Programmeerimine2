using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Scoreboards.Commands
{
    public class SaveScoreboardCommandHandler : IRequestHandler<SaveScoreboardCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveScoreboardCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveScoreboardCommand request, CancellationToken cancellationToken)
        {
            Scoreboard scoreboard;

            if (request.Id == 0)
            {
                scoreboard = new Scoreboard();
                _unitOfWork.Scoreboards.Add(scoreboard);
            }
            else
            {
                scoreboard = await _unitOfWork.Scoreboards.GetByIdAsync(request.Id, cancellationToken);
                if (scoreboard == null)
                {
                    return OperationResult<int>.NotFound("Scoreboard not found");
                }
            }

            scoreboard.Place = request.Place;
            scoreboard.Points = request.Points;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<int>.Success(scoreboard.Id);
        }
    }
}