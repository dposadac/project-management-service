using FluentValidation;
using Kanban.Application.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Features.Projects.UpdateProject;

/// <summary>
/// Valida el formato de <see cref="UpdateProjectCommand"/> antes de que el Handler se ejecute.
/// Tampoco comprueba que el proyecto exista. Esa no es una validacion de formato sino el resultado
/// del caso de uso, y produce 404, no 400: corresponde al Handler.
/// </summary>
public sealed class UpdateProjectValidator : AbstractValidator<UpdateProjectCommand>
{
    private readonly IKanbanDbContext _context;

    /// <summary>
    /// Construye el validador.
    /// </summary>
    /// <param name="context">Acceso a datos, necesario para comprobar el estado contra la base.</param>
    public UpdateProjectValidator(IKanbanDbContext context)
    {
        _context = context;

        RuleFor(command => command.IdempotencyKey).ValidIdempotencyKey();

        RuleFor(command => command.Id)
            .NotEqual(Guid.Empty).WithMessage("El identificador del proyecto es obligatorio.");

        RuleFor(command => command.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede superar los 200 caracteres.");

        RuleFor(command => command.Description)
            .NotEmpty().WithMessage("La descripcion es obligatoria.")
            .MaximumLength(2000).WithMessage("La descripcion no puede superar los 2000 caracteres.");

        RuleFor(command => command.StartDate)
            .NotEqual(default(DateTimeOffset)).WithMessage("La fecha de inicio es obligatoria.");

        RuleFor(command => command.EndDate)
            .NotEqual(default(DateTimeOffset)).WithMessage("La fecha de fin es obligatoria.");

        // FR-020: consulta REAL a la base de datos, nunca una lista fija en el codigo.
        RuleFor(command => command.StatusId)
            .NotEqual(Guid.Empty).WithMessage("El estado es obligatorio.")
            .MustAsync(StatusExistsAsync).WithMessage("El estado enviado no es valido.");
    }

    private Task<bool> StatusExistsAsync(Guid statusId, CancellationToken cancellationToken) =>
        _context.StatusProjects.AnyAsync(status => status.Id == statusId, cancellationToken);
}
