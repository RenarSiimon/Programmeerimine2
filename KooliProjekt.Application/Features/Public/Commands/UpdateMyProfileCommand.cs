using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Data.Repositories;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Commands
{
    public class UpdateMyProfileCommand : IRequest<OperationResult>
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string NewPassword { get; set; }
    }

    public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public UpdateMyProfileCommandHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();
            if (!userId.HasValue)
            {
                return OperationResult.Failure("Authentication is required.");
            }

            var user = await _unitOfWork.Users.GetByIdAsync(userId.Value, cancellationToken);
            if (user == null)
            {
                return OperationResult.NotFound("User not found.");
            }

            if (await _unitOfWork.Users.Get().AnyAsync(other => other.Id != user.Id && (other.Username == request.Username || other.Email == request.Email), cancellationToken))
            {
                return OperationResult.Failure("Username or email is already in use.");
            }

            user.Username = request.Username;
            user.Email = request.Email;
            if (!string.IsNullOrWhiteSpace(request.NewPassword))
            {
                user.Password = PasswordHelper.Hash(request.NewPassword);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return OperationResult.Success();
        }
    }

    public class UpdateMyProfileCommandValidator : AbstractValidator<UpdateMyProfileCommand>
    {
        public UpdateMyProfileCommandValidator()
        {
            RuleFor(command => command.Username).NotEmpty().MaximumLength(100);
            RuleFor(command => command.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(command => command.NewPassword)
                .MinimumLength(8)
                .When(command => !string.IsNullOrWhiteSpace(command.NewPassword));
        }
    }
}
