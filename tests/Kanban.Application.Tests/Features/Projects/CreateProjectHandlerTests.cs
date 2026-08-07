using Kanban.Application.Features.Projects.CreateProject;
using Kanban.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Tests.Features.Projects;

/// <summary>
/// Caso de uso de creacion de proyectos (spec, FR-001 a FR-002).
/// <para>
/// Aqui NO se prueba la idempotencia: ya no vive en este Handler sino en el
/// <c>IdempotencyBehavior</c>, y sus pruebas estan en <c>Behaviors/IdempotencyBehaviorTests</c>.
/// </para>
/// </summary>
public sealed class CreateProjectHandlerTests
{
    [Fact]
    public async Task Given_ValidCommand_When_CreatingProject_Then_PersistsProjectAndReturnsGeneratedId()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var handler = new CreateProjectHandler(context);
        var command = Command(statusId, "abc-123");

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal("Plataforma de gestion Scrum", response.Name);
        Assert.Single(await context.Projects.ToListAsync());
    }

    [Fact]
    public async Task Given_TwoCommands_When_CreatingProjects_Then_ServerGeneratesADistinctIdentifierForEach()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var handler = new CreateProjectHandler(context);

        // Act
        var first = await handler.Handle(Command(statusId, "clave-1"), CancellationToken.None);
        var second = await handler.Handle(Command(statusId, "clave-2"), CancellationToken.None);

        // Assert
        // El identificador lo genera SIEMPRE el servidor: el Command no tiene por donde recibirlo.
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(2, (await context.Projects.ToListAsync()).Count);
    }

    [Fact]
    public async Task Given_EndDateBeforeStartDate_When_CreatingProject_Then_ThrowsDomainExceptionAndPersistsNothing()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var handler = new CreateProjectHandler(context);
        var invalid = Command(statusId, "abc-123") with { EndDate = ProjectsTestContext.Start.AddDays(-1) };

        // Act
        var act = async () => await handler.Handle(invalid, CancellationToken.None);

        // Assert
        // La regla la impone la entidad de dominio, no el Handler ni el Validator.
        await Assert.ThrowsAsync<DomainException>(act);
        Assert.Empty(await context.Projects.ToListAsync());
    }

    private static CreateProjectCommand Command(Guid statusId, string idempotencyKey) => new(
        "Plataforma de gestion Scrum",
        "Modulo inicial de gestion de proyectos agiles",
        ProjectsTestContext.Start,
        ProjectsTestContext.Start.AddMonths(4),
        statusId,
        idempotencyKey);
}
