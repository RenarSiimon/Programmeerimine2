using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Users.Commands
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            User user;

            if (request.Id == 0)
            {
                user = new User();
                _unitOfWork.Users.Add(user);
            }
            else
            {
                user = await _unitOfWork.Users.GetByIdAsync(request.Id, cancellationToken);
                if (user == null)
                {
                    return OperationResult<int>.NotFound("User not found");
                }
            }

            user.Username = request.Username;
            user.IsAdmin = request.IsAdmin;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<int>.Success(user.Id);
        }
    }
}