using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Teams.Commands
{
    public class AddFileCommandValidator : AbstractValidator<AddFileCommand>
    {
        private const long MaximumFileSize = 5 * 1024 * 1024;

        public AddFileCommandValidator(IUnitOfWork unitOfWork)
        {
            RuleFor(command => command.TeamId)
                .GreaterThan(0)
                .MustAsync((teamId, cancellationToken) => TeamExistsAsync(unitOfWork, teamId, cancellationToken))
                .WithMessage("Team not found.");

            RuleFor(command => command.File)
                .NotNull()
                .WithMessage("A file is required.")
                .Must(file => file == null || file.Length <= MaximumFileSize)
                .WithMessage("The file must be 5 MB or smaller.")
                .Must(HasFileName)
                .WithMessage("The file must have a valid name.");
        }

        private static Task<bool> TeamExistsAsync(IUnitOfWork unitOfWork, int teamId, CancellationToken cancellationToken)
        {
            return unitOfWork.Teams.Get().AnyAsync(team => team.Id == teamId, cancellationToken);
        }

        private static bool HasFileName(IFormFile file)
        {
            return file != null && !string.IsNullOrWhiteSpace(file.FileName);
        }
    }
}
