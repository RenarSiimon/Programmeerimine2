using KooliProjekt.Application.Data;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Infrastructure.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Commands
{
    public class RegisterUserCommand : IRequest<OperationResult<int>>
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public RegisterUserCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            if (await _context.Users.AnyAsync(user => user.Username == request.Username || user.Email == request.Email, cancellationToken))
            {
                return OperationResult<int>.Failure("Username or email is already in use.");
            }

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Password = PasswordHelper.Hash(request.Password),
                IsAdmin = false,
                Role = Role.USER
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);
            return OperationResult<int>.Success(user.Id);
        }
    }

    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(command => command.Username).NotEmpty().MaximumLength(100);
            RuleFor(command => command.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(command => command.Password).NotEmpty().MinimumLength(8);
        }
    }
}
