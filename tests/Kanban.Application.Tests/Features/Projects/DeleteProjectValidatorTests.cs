using Kanban.Application.Features.Projects.DeleteProject;

namespace Kanban.Application.Tests.Features.Projects;

/// <summary>
/// Reglas de formato del slice de eliminacion.
/// </summary>
public sealed class DeleteProjectValidatorTests
{
    private readonly DeleteProjectValidator _validator = new();

    [Fact]
    public void Given_MissingIdempotencyKey_When_Validating_Then_Fails()
    {
        // Arrange
        var command = new DeleteProjectCommand(Guid.NewGuid(), string.Empty);

        // Act
        var result = _validator.Validate(command);

        // Assert
        // La cabecera es obligatoria tambien al eliminar: sin ella no hay 400 que corregir sino un
        // borrado que no se puede reintentar sin riesgo.
        Assert.Contains(result.Errors, error => error.PropertyName == "IdempotencyKey");
    }

    [Fact]
    public void Given_EmptyProjectId_When_Validating_Then_Fails()
    {
        // Arrange
        var command = new DeleteProjectCommand(Guid.Empty, "abc-123");

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.Contains(result.Errors, error => error.PropertyName == "Id");
    }

    [Fact]
    public void Given_ValidCommand_When_Validating_Then_Succeeds()
    {
        // Arrange
        var command = new DeleteProjectCommand(Guid.NewGuid(), "abc-123");

        // Act
        var result = _validator.Validate(command);

        // Assert
        // No comprueba que el proyecto exista: eso produce 404 y corresponde al Handler.
        Assert.True(result.IsValid);
    }
}
