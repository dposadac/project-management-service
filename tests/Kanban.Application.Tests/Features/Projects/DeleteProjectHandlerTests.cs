using Kanban.Application.Features.Projects.DeleteProject;
using Kanban.Domain.Entities;
using Kanban.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Tests.Features.Projects;

/// <summary>
/// Caso de uso de eliminacion de un proyecto (spec, FR-016).
/// </summary>
public sealed class DeleteProjectHandlerTests
{
    [Fact]
    public async Task Given_ExistingProject_When_Deleting_Then_RemovesItFromStore()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var project = new Project("Plataforma", "Modulo", ProjectsTestContext.Start, ProjectsTestContext.Start.AddMonths(4), statusId);
        context.Projects.Add(project);
        await context.SaveChangesAsync();
        var handler = new DeleteProjectHandler(context);

        // Act
        await handler.Handle(new DeleteProjectCommand(project.Id, "abc-123"), CancellationToken.None);

        // Assert
        Assert.Empty(await context.Projects.ToListAsync());
    }

    [Fact]
    public async Task Given_AlreadyDeletedProject_When_DeletingAgain_Then_ThrowsNotFoundException()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var project = new Project("Plataforma", "Modulo", ProjectsTestContext.Start, ProjectsTestContext.Start.AddMonths(4), statusId);
        context.Projects.Add(project);
        await context.SaveChangesAsync();
        var handler = new DeleteProjectHandler(context);
        await handler.Handle(new DeleteProjectCommand(project.Id, "abc-123"), CancellationToken.None);

        // Act
        var act = async () => await handler.Handle(new DeleteProjectCommand(project.Id, "abc-123"), CancellationToken.None);

        // Assert
        // El Handler visto en aislado responde siempre igual sobre un proyecto que ya no esta. En
        // el pipeline completo, repetir con la MISMA clave nunca llega hasta aqui: el
        // IdempotencyBehavior reproduce el 204 original antes.
        await Assert.ThrowsAsync<NotFoundException>(act);
        Assert.Empty(await context.Projects.ToListAsync());
    }

    [Fact]
    public async Task Given_NonExistentId_When_Deleting_Then_ThrowsNotFoundException()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out _);
        var handler = new DeleteProjectHandler(context);

        // Act
        var act = async () => await handler.Handle(new DeleteProjectCommand(Guid.NewGuid(), "abc-123"), CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }
}
