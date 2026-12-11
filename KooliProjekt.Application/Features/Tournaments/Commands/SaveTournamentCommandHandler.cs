using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Tournaments.Commands
{
    public class SaveTournamentCommandHandler : IRequestHandler<SaveTournamentCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveTournamentCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveTournamentCommand request, CancellationToken cancellationToken)
        {
            Tournament tournament;

            if (request.Id == 0)
            {
                tournament = new Tournament();
                _unitOfWork.Tournaments.Add(tournament);
            }
            else
            {
                tournament = await _unitOfWork.Tournaments.GetByIdAsync(request.Id, cancellationToken);
                if (tournament == null)
                {
                    return OperationResult<int>.NotFound("Tournament not found");
                }
            }

            tournament.Name = request.Name;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<int>.Success(tournament.Id);
        }
    }
}