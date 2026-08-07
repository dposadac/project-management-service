using Kanban.Application.Features.Projects.ListProjects;

namespace Kanban.Application.Tests.Features.Projects;

/// <summary>
/// Reglas de paginacion y de rango del listado (spec, FR-011).
/// </summary>
public sealed class ListProjectsValidatorTests
{
    private readonly ListProjectsValidator _validator = new();

    [Fact]
    public void Given_MissingIdempotencyKey_When_Validating_Then_Fails()
    {
        // Arrange
        var query = Query() with { IdempotencyKey = string.Empty };

        // Act
        var result = _validator.Validate(query);

        // Assert
        // La cabecera es obligatoria tambien en la consulta.
        Assert.Contains(result.Errors, error => error.PropertyName == "IdempotencyKey");
    }

    [Fact]
    public void Given_PageSizeAbove100_When_Validating_Then_Fails()
    {
        // Arrange
        var query = Query() with { PageSize = 101 };

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.Contains(result.Errors, error => error.PropertyName == "PageSize");
    }

    [Fact]
    public void Given_PageBelow1_When_Validating_Then_Fails()
    {
        // Arrange
        var query = Query() with { Page = 0 };

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.Contains(result.Errors, error => error.PropertyName == "Page");
    }

    [Fact]
    public void Given_StartDateFromAfterStartDateTo_When_Validating_Then_Fails()
    {
        // Arrange
        var query = Query() with
        {
            StartDateFrom = ProjectsTestContext.Start.AddDays(5),
            StartDateTo = ProjectsTestContext.Start
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Given_OnlyOneEndOfTheRange_When_Validating_Then_Succeeds()
    {
        // Arrange
        var query = Query() with { StartDateFrom = ProjectsTestContext.Start };

        // Act
        var result = _validator.Validate(query);

        // Assert
        // Cada extremo del rango es opcional de forma independiente (spec, FR-010).
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Given_NoParameters_When_Validating_Then_SucceedsWithDefaults()
    {
        // Arrange
        var query = Query();

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(1, query.Page);
        Assert.Equal(20, query.PageSize);
    }

    private static ListProjectsQuery Query() =>
        new(null, null, null, null) { IdempotencyKey = "abc-123" };
}
