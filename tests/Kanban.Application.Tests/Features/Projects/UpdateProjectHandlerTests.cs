using Kanban.Application.Features.Projects.UpdateProject;
using Kanban.Domain.Entities;
using Kanban.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Tests.Features.Projects;

/// <summary>
/// Caso de uso de reemplazo completo de un proyecto (spec, FR-013 a FR-015a).
/// </summary>
public sealed class UpdateProjectHandlerTests
{
    [Fact]
    public async Task Given_ExistingProject_When_Updating_Then_PersistsNewValues()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var project = await SeedProjectAsync(context, statusId);
        var handler = new UpdateProjectHandler(context);

        // Act
        var response = await handler.Handle(Command(project.Id, statusId), CancellationToken.None);

        // Assert
        Assert.Equal("Plataforma de gestion Scrum v2", response.Name);
        Assert.Equal("Plataforma de gestion Scrum v2", (await context.Projects.SingleAsync()).Name);
    }

    [Fact]
    public async Task Given_ExistingProject_When_Updating_Then_PreservesOriginalCreatedAt()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var project = await SeedProjectAsync(context, statusId);
        var originalCreatedAt = project.CreatedAt;
        var handler = new UpdateProjectHandler(context);

        // Act
        var response = await handler.Handle(Command(project.Id, statusId), CancellationToken.None);

        // Assert
        // Actualizar no re-crea el proyecto.
        Assert.Equal(originalCreatedAt, response.CreatedAt);
    }

    [Fact]
    public async Task Given_NonExistentId_When_Updating_Then_ThrowsNotFoundException()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var handler = new UpdateProjectHandler(context);

        // Act
        var act = async () => await handler.Handle(Command(Guid.NewGuid(), statusId), CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        Assert.Empty(await context.Projects.ToListAsync());
    }

    [Fact]
    public async Task Given_SameRequestRepeated_When_Updating_Then_FinalStateIsIdentical()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var project = await SeedProjectAsync(context, statusId);
        var handler = new UpdateProjectHandler(context);
        var command = Command(project.Id, statusId);
        var first = await handler.Handle(command, CancellationToken.None);

        // Act
        var second = await handler.Handle(command, CancellationToken.None);

        // Assert
        // Idempotencia natural del reemplazo completo (spec, FR-015).
        Assert.Equal(first.Name, second.Name);
        Assert.Equal(first.EndDate, second.EndDate);
        Assert.Equal(first.StatusId, second.StatusId);
    }

    [Fact]
    public async Task Given_EndDateBeforeStartDate_When_Updating_Then_ThrowsDomainExceptionAndLeavesProjectUnchanged()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var project = await SeedProjectAsync(context, statusId);
        var invalid = Command(project.Id, statusId) with { EndDate = ProjectsTestContext.Start.AddDays(-1) };
        var handler = new UpdateProjectHandler(context);

        // Act
        var act = async () => await handler.Handle(invalid, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<DomainException>(act);
        Assert.Equal("Plataforma de gestion Scrum", (await context.Projects.SingleAsync()).Name);
    }

    private static UpdateProjectCommand Command(Guid id, Guid statusId) => new(
        id,
        "Plataforma de gestion Scrum v2",
        "Version actualizada",
        ProjectsTestContext.Start,
        ProjectsTestContext.Start.AddMonths(6),
        statusId,
        "abc-123");

    private static async Task<Project> SeedProjectAsync(DbContext context, Guid statusId)
    {
        var project = new Project(
            "Plataforma de gestion Scrum",
            "Modulo inicial",
            ProjectsTestContext.Start,
            ProjectsTestContext.Start.AddMonths(4),
            statusId);

        context.Add(project);
        await context.SaveChangesAsync();

        return project;
    }
}
