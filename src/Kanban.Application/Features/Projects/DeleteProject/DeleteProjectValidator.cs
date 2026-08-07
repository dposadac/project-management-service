using FluentValidation;
using Kanban.Application.Contracts;

namespace Kanban.Application.Features.Projects.DeleteProject;

/// <summary>
/// Valida el formato de <see cref="DeleteProjectCommand"/> antes de que el Handler se ejecute.
/// <para>
/// No comprueba que el proyecto exista: eso no es formato sino el resultado del caso de uso, y
/// produce 404 y no 400. Corresponde al Handler.
/// </para>
/// </summary>
public sealed class DeleteProjectValidator : AbstractValidator<DeleteProjectCommand>
{
    /// <summary>
    /// Construye el validador.
    /// </summary>
    public DeleteProjectValidator()
    {
        RuleFor(command => command.IdempotencyKey).ValidIdempotencyKey();

        RuleFor(command => command.Id)
            .NotEqual(Guid.Empty).WithMessage("El identificador del proyecto es obligatorio.");
    }
}
