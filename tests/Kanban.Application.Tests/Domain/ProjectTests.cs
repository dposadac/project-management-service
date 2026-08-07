using Kanban.Domain.Entities;
using Kanban.Domain.Exceptions;

namespace Kanban.Application.Tests.Domain;

/// <summary>
/// La invariante de fechas de <see cref="Project"/> es la UNICA regla de negocio propia de la
/// entidad (spec, FR-019). Estas pruebas son su fuente de verdad: si alguien la duplica en un
/// Validator, estas pruebas seguiran pasando pero la HU quedara incompleta por tener la regla en
/// dos capas.
/// </summary>
public sealed class ProjectTests
{
    private static readonly DateTimeOffset _start = new(2026, 8, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly Guid _anyStatusId = Guid.NewGuid();

    [Fact]
    public void Given_EndDateBeforeStartDate_When_CreatingProject_Then_ThrowsDomainException()
    {
        // Arrange
        var endBeforeStart = _start.AddDays(-1);

        // Act
        Action act = () => _ = new Project("Plataforma", "Descripcion", _start, endBeforeStart, _anyStatusId);

        // Assert
        var exception = Assert.Throws<DomainException>(act);
        Assert.Equal("endDate", exception.Field);
    }

    [Fact]
    public void Given_EndDateEqualToStartDate_When_CreatingProject_Then_Succeeds()
    {
        // Arrange
        var sameInstant = _start;

        // Act
        var project = new Project("Plataforma", "Descripcion", _start, sameInstant, _anyStatusId);

        // Assert
        // La regla es ">=", no ">": un proyecto de un solo instante es valido.
        Assert.Equal(_start, project.EndDate);
    }

    [Fact]
    public void Given_ValidDates_When_CreatingProject_Then_AssignsIdentityAndLeavesUpdatedAtNull()
    {
        // Arrange
        var end = _start.AddMonths(4);

        // Act
        var project = new Project("Plataforma", "Descripcion", _start, end, _anyStatusId);

        // Assert
        Assert.NotEqual(Guid.Empty, project.Id);
        Assert.Null(project.UpdatedAt);
    }

    [Fact]
    public void Given_EndDateBeforeStartDate_When_UpdatingProject_Then_ThrowsDomainException()
    {
        // Arrange
        var project = new Project("Plataforma", "Descripcion", _start, _start.AddMonths(4), _anyStatusId);

        // Act
        Action act = () => project.Update("Otro", "Otra", _start, _start.AddDays(-1), _anyStatusId);

        // Assert
        var exception = Assert.Throws<DomainException>(act);
        Assert.Equal("endDate", exception.Field);
    }

    [Fact]
    public void Given_EndDateBeforeStartDate_When_UpdatingProject_Then_LeavesProjectUnchanged()
    {
        // Arrange
        var project = new Project("Plataforma", "Descripcion", _start, _start.AddMonths(4), _anyStatusId);

        // Act
        Assert.Throws<DomainException>(
            () => project.Update("Otro", "Otra", _start, _start.AddDays(-1), _anyStatusId));

        // Assert
        // La invariante se comprueba ANTES de mutar: un rechazo no deja la entidad a medias.
        Assert.Equal("Plataforma", project.Name);
        Assert.Null(project.UpdatedAt);
    }

    [Fact]
    public void Given_ValidData_When_UpdatingProject_Then_ReplacesEveryFieldAndStampsUpdatedAt()
    {
        // Arrange
        var project = new Project("Plataforma", "Descripcion", _start, _start.AddMonths(4), _anyStatusId);
        var newStatusId = Guid.NewGuid();
        var newEnd = _start.AddMonths(6);

        // Act
        project.Update("Plataforma v2", "Descripcion v2", _start, newEnd, newStatusId);

        // Assert
        Assert.Equal("Plataforma v2", project.Name);
        Assert.Equal("Descripcion v2", project.Description);
        Assert.Equal(newEnd, project.EndDate);
        Assert.Equal(newStatusId, project.StatusId);
        Assert.NotNull(project.UpdatedAt);
    }
}
