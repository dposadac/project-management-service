using Kanban.Application.Features.Projects.ListProjects;
using Kanban.Domain.Entities;
using Kanban.Infrastructure.Persistence;

namespace Kanban.Application.Tests.Features.Projects;

/// <summary>
/// Caso de uso de consulta paginada y filtrada de proyectos (spec, FR-007 a FR-012).
/// </summary>
public sealed class ListProjectsHandlerTests
{
    [Fact]
    public async Task Given_25Projects_When_ListingWithoutParameters_Then_ReturnsFirstPageOf20AndTotalOf25()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        SeedProjects(context, statusId, count: 25);
        var handler = new ListProjectsHandler(context);

        // Act
        var response = await handler.Handle(Query(), CancellationToken.None);

        // Assert
        Assert.Equal(25, response.Total);
        Assert.Equal(20, response.Items.Count);
        Assert.Equal(1, response.Page);
    }

    [Fact]
    public async Task Given_ProjectNamedInMixedCase_When_FilteringByLowercaseFragment_Then_ReturnsIt()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        context.Projects.Add(NewProject("Plataforma de GESTION Scrum", statusId, ProjectsTestContext.Start));
        await context.SaveChangesAsync();
        var handler = new ListProjectsHandler(context);

        // Act
        var response = await handler.Handle(Query() with { Name = "gestion" }, CancellationToken.None);

        // Assert
        // La comparacion no distingue mayusculas de minusculas.
        Assert.Single(response.Items);
    }

    [Fact]
    public async Task Given_ProjectsInSeveralStatuses_When_FilteringByStatusId_Then_ReturnsOnlyThatStatus()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        var otherStatusId = Guid.NewGuid();
        context.Projects.Add(NewProject("Uno", statusId, ProjectsTestContext.Start));
        context.Projects.Add(NewProject("Dos", otherStatusId, ProjectsTestContext.Start));
        await context.SaveChangesAsync();
        var handler = new ListProjectsHandler(context);

        // Act
        var response = await handler.Handle(Query() with { StatusId = otherStatusId }, CancellationToken.None);

        // Assert
        Assert.Single(response.Items);
        Assert.Equal("Dos", response.Items[0].Name);
    }

    [Fact]
    public async Task Given_ProjectsWithVariousStartDates_When_FilteringByRange_Then_ReturnsInclusiveMatches()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        context.Projects.Add(NewProject("Antes", statusId, ProjectsTestContext.Start.AddDays(-5)));
        context.Projects.Add(NewProject("Limite", statusId, ProjectsTestContext.Start));
        context.Projects.Add(NewProject("Despues", statusId, ProjectsTestContext.Start.AddDays(5)));
        await context.SaveChangesAsync();
        var handler = new ListProjectsHandler(context);

        var query = Query() with
        {
            StartDateFrom = ProjectsTestContext.Start,
            StartDateTo = ProjectsTestContext.Start.AddDays(5)
        };

        // Act
        var response = await handler.Handle(query, CancellationToken.None);

        // Assert
        // Ambos extremos incluidos: "Limite" y "Despues" entran, "Antes" no.
        Assert.Equal(2, response.Total);
    }

    [Fact]
    public async Task Given_PageBeyondLastResult_When_Listing_Then_ReturnsEmptyItemsWithRealTotal()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        SeedProjects(context, statusId, count: 3);
        var handler = new ListProjectsHandler(context);

        // Act
        var response = await handler.Handle(Query() with { Page = 9999 }, CancellationToken.None);

        // Assert
        // Una pagina vacia por exceso de indice es una respuesta valida, no un 404 (spec, A-7).
        Assert.Empty(response.Items);
        Assert.Equal(3, response.Total);
    }

    [Fact]
    public async Task Given_SeveralProjects_When_Listing_Then_OrdersByCreatedAtDescending()
    {
        // Arrange
        using var context = ProjectsTestContext.CreateWithSeededStatus(out var statusId);
        SeedProjects(context, statusId, count: 3);
        var handler = new ListProjectsHandler(context);

        // Act
        var response = await handler.Handle(Query(), CancellationToken.None);

        // Assert
        // El orden fijo es lo que hace la paginacion reproducible (research.md R-11).
        Assert.True(response.Items[0].CreatedAt >= response.Items[^1].CreatedAt);
    }

    private static ListProjectsQuery Query() => new(null, null, null, null);

    private static Project NewProject(string name, Guid statusId, DateTimeOffset startDate) =>
        new(name, "Descripcion", startDate, startDate.AddMonths(3), statusId);

    private static void SeedProjects(KanbanDbContext context, Guid statusId, int count)
    {
        for (var index = 0; index < count; index++)
        {
            context.Projects.Add(
                NewProject($"Proyecto {index:D2}", statusId, ProjectsTestContext.Start));
        }

        context.SaveChanges();
    }
}
