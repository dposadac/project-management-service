using Kanban.Application.Features.Projects.UpdateProject;

namespace Kanban.Application.Tests.Features.Projects;

/// <summary>
/// Reglas de formato del slice de actualizacion.
/// </summary>
public sealed class UpdateProjectValidatorTests
{
    [Fact]
    public async Task Given_MissingIdempotencyKey_When_Validating_Then_Fails()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var validator = new UpdateProjectValidator(context);
        var command = Command(statusId) with { IdempotencyKey = string.Empty };

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        Assert.Contains(result.Errors, error => error.PropertyName == "IdempotencyKey");
    }

    [Fact]
    public async Task Given_NonExistentStatusId_When_Validating_Then_Fails()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out _);
        var validator = new UpdateProjectValidator(context);

        // Act
        var result = await validator.ValidateAsync(Command(Guid.NewGuid()));

        // Assert
        // La comprobacion se resolvio consultando la base, no una lista fija (FR-020).
        Assert.Contains(result.Errors, error => error.ErrorMessage == "El estado enviado no es valido.");
    }

    [Fact]
    public async Task Given_EndDateBeforeStartDate_When_Validating_Then_ValidatorDoesNotComplain()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var validator = new UpdateProjectValidator(context);
        var command = Command(statusId) with { EndDate = ProjectsTestContext.Start.AddDays(-1) };

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        // Deliberado: la regla de fechas vive en la entidad de dominio, no aqui (spec, FR-019).
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Given_ValidCommand_When_Validating_Then_Succeeds()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var validator = new UpdateProjectValidator(context);

        // Act
        var result = await validator.ValidateAsync(Command(statusId));

        // Assert
        Assert.True(result.IsValid);
    }

    private static UpdateProjectCommand Command(Guid statusId) => new(
        Guid.NewGuid(),
        "Plataforma de gestion Scrum v2",
        "Version actualizada",
        ProjectsTestContext.Start,
        ProjectsTestContext.Start.AddMonths(6),
        statusId,
        "abc-123");
}
