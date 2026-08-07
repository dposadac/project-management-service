using FluentValidation;
using Kanban.Application.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Features.Projects.CreateProject;

/// <summary>
/// Valida el formato de <see cref="CreateProjectCommand"/> antes de que el Handler se ejecute.
/// <para>
/// NO valida que <c>EndDate &gt;= StartDate</c>. Esa regla vive dentro de la entidad
/// <c>Project</c> y es su UNICA fuente de verdad (spec, FR-019). Duplicarla aqui haria la HU
/// incompleta aunque el endpoint funcionara igual.
/// </para>
/// </summary>
public sealed class CreateProjectValidator : AbstractValidator<CreateProjectCommand>
{
    private readonly IKanbanDbContext _context;

    /// <summary>
    /// Construye el validador.
    /// </summary>
    /// <param name="context">Acceso a datos, necesario para comprobar el estado contra la base.</param>
    public CreateProjectValidator(IKanbanDbContext context)
    {
        _context = context;

        RuleFor(command => command.IdempotencyKey).ValidIdempotencyKey();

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

        RuleFor(command => command.StatusId)
            .NotEqual(Guid.Empty).WithMessage("El estado es obligatorio.")
            .MustAsync(StatusExistsAsync).WithMessage("El estado enviado no es valido.");
    }

    private Task<bool> StatusExistsAsync(Guid statusId, CancellationToken cancellationToken) =>
        _context.StatusProjects.AnyAsync(status => status.Id == statusId, cancellationToken);
}
