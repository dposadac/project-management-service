using Kanban.Application.Features.Projects.CreateProject;

namespace Kanban.Application.Tests.Features.Projects;

/// <summary>
/// Reglas de formato del slice de creacion.
/// <para>
/// Comprueba tambien, por omision deliberada, que el Validator NO valida la relacion entre fechas:
/// esa regla vive en la entidad de dominio y duplicarla aqui haria la HU incompleta (spec, FR-019).
/// </para>
/// </summary>
public sealed class CreateProjectValidatorTests
{
    [Fact]
    public async Task Given_BlankName_When_Validating_Then_Fails()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var validator = new CreateProjectValidator(context);
        var command = Command(statusId) with { Name = "   " };

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        Assert.Contains(result.Errors, error => error.PropertyName == "Name");
    }

    [Fact]
    public async Task Given_NameLongerThan200_When_Validating_Then_Fails()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var validator = new CreateProjectValidator(context);
        var command = Command(statusId) with { Name = new string('a', 201) };

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        Assert.Contains(result.Errors, error => error.PropertyName == "Name");
    }

    [Fact]
    public async Task Given_DescriptionLongerThan2000_When_Validating_Then_Fails()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var validator = new CreateProjectValidator(context);
        var command = Command(statusId) with { Description = new string('a', 2001) };

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        Assert.Contains(result.Errors, error => error.PropertyName == "Description");
    }

    [Fact]
    public async Task Given_MissingIdempotencyKey_When_Validating_Then_Fails()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var validator = new CreateProjectValidator(context);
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
        var validator = new CreateProjectValidator(context);
        var command = Command(Guid.NewGuid());

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        // La comprobacion se resolvio consultando la base, no una lista fija (FR-020).
        Assert.Contains(result.Errors, error => error.ErrorMessage == "El estado enviado no es valido.");
    }

    [Fact]
    public async Task Given_EndDateBeforeStartDate_When_Validating_Then_ValidatorDoesNotComplain()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var validator = new CreateProjectValidator(context);
        var command = Command(statusId) with { EndDate = ProjectsTestContext.Start.AddDays(-1) };

        // Act
        var result = await validator.ValidateAsync(command);

        // Assert
        // Deliberado: la regla de fechas NO esta aqui. Si esta prueba empieza a fallar, alguien la
        // duplico en el Validator y hay que quitarla de ahi, no cambiar esta prueba.
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Given_ValidCommand_When_Validating_Then_Succeeds()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var validator = new CreateProjectValidator(context);

        // Act
        var result = await validator.ValidateAsync(Command(statusId));

        // Assert
        Assert.True(result.IsValid);
    }

    private static CreateProjectCommand Command(Guid statusId) => new(
        "Plataforma de gestion Scrum",
        "Modulo inicial de gestion de proyectos agiles",
        ProjectsTestContext.Start,
        ProjectsTestContext.Start.AddMonths(4),
        statusId,
        "abc-123");
}
