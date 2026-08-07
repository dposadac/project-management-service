using Kanban.Application.Behaviors;
using Kanban.Application.Contracts;
using Kanban.Domain.Exceptions;
using Kanban.Infrastructure.Idempotency;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace Kanban.Application.Tests.Behaviors;

/// <summary>
/// Idempotencia por cabecera aplicada en el pipeline, sin persistencia.
/// <para>
/// Se prueba contra el almacen REAL en memoria y no contra un doble: el comportamiento observable
/// depende de la caducidad y del ambito que implementa ese almacen, y un doble los daria por
/// buenos sin comprobarlos.
/// </para>
/// </summary>
public sealed class IdempotencyBehaviorTests
{
    /// <summary>
    /// Instante fijo usado en las peticiones, para que ninguna prueba dependa del reloj.
    /// Es propiedad y no campo: un <c>private static readonly</c> tendria que llamarse
    /// <c>_moment</c> para IDE1006 y <c>Moment</c> para StyleCop a la vez.
    /// </summary>
    private static DateTimeOffset Moment => new(2026, 8, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Given_SameKeyAndSameBody_When_Handling_Then_ExecutesOnceAndReplaysFirstResponse()
    {
        // Arrange
        var behavior = Behavior();
        var calls = 0;
        var request = new Ping("hola", Moment, "abc-123");

        // Act
        var first = await behavior.Handle(request, Next(() => ++calls), CancellationToken.None);
        var replay = await behavior.Handle(request, Next(() => ++calls), CancellationToken.None);

        // Assert
        Assert.Equal(1, calls);
        Assert.Equal(first, replay);
    }

    [Fact]
    public async Task Given_SameKeyAndDifferentBody_When_Handling_Then_ThrowsIdempotencyConflictException()
    {
        // Arrange
        var behavior = Behavior();
        var calls = 0;
        await behavior.Handle(new Ping("hola", Moment, "abc-123"), Next(() => ++calls), CancellationToken.None);
        var different = new Ping("adios", Moment, "abc-123");

        // Act
        var act = async () => await behavior.Handle(different, Next(() => ++calls), CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<IdempotencyConflictException>(act);
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Given_SameInstantWithDifferentOffsets_When_Handling_Then_TreatsItAsReplayAndNotAsConflict()
    {
        // Arrange
        var behavior = Behavior();
        var calls = 0;
        var utc = new Ping("hola", Moment, "abc-123");
        var shifted = new Ping("hola", new DateTimeOffset(2026, 8, 1, 2, 0, 0, TimeSpan.FromHours(2)), "abc-123");

        // Act
        var first = await behavior.Handle(utc, Next(() => ++calls), CancellationToken.None);
        var replay = await behavior.Handle(shifted, Next(() => ++calls), CancellationToken.None);

        // Assert
        // La huella normaliza las fechas a UTC. Sin eso, el mismo instante expresado con otro
        // desfase produciria un 409 falso.
        Assert.Equal(first, replay);
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Given_DifferentKeys_When_Handling_Then_ExecutesEveryTime()
    {
        // Arrange
        var behavior = Behavior();
        var calls = 0;

        // Act
        await behavior.Handle(new Ping("hola", Moment, "clave-1"), Next(() => ++calls), CancellationToken.None);
        await behavior.Handle(new Ping("hola", Moment, "clave-2"), Next(() => ++calls), CancellationToken.None);

        // Assert
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task Given_SameKeyOnTwoDifferentOperations_When_Handling_Then_DoesNotMixTheirResponses()
    {
        // Arrange
        var store = Store();
        var pings = new IdempotencyBehavior<Ping, Pong>(store);
        var pongs = new IdempotencyBehavior<Echo, Pong>(store);
        var calls = 0;

        // Act
        await pings.Handle(new Ping("hola", Moment, "abc-123"), Next(() => ++calls), CancellationToken.None);
        await pongs.Handle(new Echo("hola", "abc-123"), Next(() => ++calls), CancellationToken.None);

        // Assert
        // El ambito es el tipo de la peticion: la misma clave contra dos operaciones son dos
        // registros distintos, no una colision.
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task Given_HandlerThatThrows_When_Retrying_Then_KeyIsStillAvailable()
    {
        // Arrange
        var behavior = Behavior();
        var request = new Ping("hola", Moment, "abc-123");
        var failing = new RequestHandlerDelegate<Pong>(() => throw new InvalidOperationException("fallo"));

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await behavior.Handle(request, failing, CancellationToken.None));

        var calls = 0;
        var response = await behavior.Handle(request, Next(() => ++calls), CancellationToken.None);

        // Assert
        // Una ejecucion fallida NO consume la clave: el cliente debe poder reintentar con la misma.
        Assert.Equal(1, calls);
        Assert.Equal(1, response.Sequence);
    }

    [Fact]
    public async Task Given_RequestWithoutIdempotencyKey_When_Handling_Then_ExecutesEveryTime()
    {
        // Arrange
        var behavior = Behavior();
        var calls = 0;
        var request = new Ping("hola", Moment, string.Empty);

        // Act
        await behavior.Handle(request, Next(() => ++calls), CancellationToken.None);
        await behavior.Handle(request, Next(() => ++calls), CancellationToken.None);

        // Assert
        // Sin clave el behavior se aparta. El 400 lo emite el Validator del slice, no este behavior.
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task Given_RequestThatIsNotIdempotent_When_Handling_Then_ExecutesEveryTime()
    {
        // Arrange
        var behavior = new IdempotencyBehavior<Plain, Pong>(Store());
        var calls = 0;
        var request = new Plain("hola");

        // Act
        await behavior.Handle(request, Next(() => ++calls), CancellationToken.None);
        await behavior.Handle(request, Next(() => ++calls), CancellationToken.None);

        // Assert
        // El behavior esta registrado para TODAS las peticiones y no debe estorbar a las que no
        // declaran IIdempotentRequest.
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task Given_OperationWithoutResponseBody_When_Replaying_Then_CompletesWithoutExecutingAgain()
    {
        // Arrange
        var behavior = new IdempotencyBehavior<Silent, Unit>(Store());
        var calls = 0;
        var request = new Silent(Guid.Parse("2b1f0d1a-0000-4000-8000-000000000001"), "abc-123");
        var next = new RequestHandlerDelegate<Unit>(() =>
        {
            calls++;
            return Task.FromResult(Unit.Value);
        });

        // Act
        await behavior.Handle(request, next, CancellationToken.None);
        await behavior.Handle(request, next, CancellationToken.None);

        // Assert
        // Es el caso del DELETE: sin cuerpo que devolver, el replay igualmente evita repetir el
        // efecto.
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Given_SimultaneousRequestsWithTheSameKey_When_Handling_Then_ExecutesOnlyOnce()
    {
        // Arrange
        var behavior = Behavior();
        var calls = 0;
        var started = new ManualResetEventSlim(false);
        var request = new Ping("hola", Moment, "abc-123");

        // El primer eslabon se entretiene a proposito para que el segundo llegue con el registro
        // aun sin guardar. Sin turno exclusivo, ambos ejecutarian.
        var slow = new RequestHandlerDelegate<Pong>(async () =>
        {
            var sequence = Interlocked.Increment(ref calls);
            started.Set();
            await Task.Delay(50).ConfigureAwait(false);
            return new Pong(sequence);
        });

        // Act
        var first = behavior.Handle(request, slow, CancellationToken.None);
        started.Wait(TimeSpan.FromSeconds(5));
        var second = behavior.Handle(request, slow, CancellationToken.None);

        var responses = await Task.WhenAll(first, second);

        // Assert
        Assert.Equal(1, calls);
        Assert.Equal(responses[0], responses[1]);
    }

    private static IdempotencyBehavior<Ping, Pong> Behavior() => new(Store());

    private static MemoryIdempotencyStore Store() => new(new MemoryCache(new MemoryCacheOptions()));

    private static RequestHandlerDelegate<Pong> Next(Func<int> onCall) =>
        () => Task.FromResult(new Pong(onCall()));

    private sealed record Pong(int Sequence);

    private sealed record Ping(string Value, DateTimeOffset When, string IdempotencyKey)
        : IRequest<Pong>, IIdempotentRequest;

    private sealed record Echo(string Value, string IdempotencyKey)
        : IRequest<Pong>, IIdempotentRequest;

    private sealed record Plain(string Value) : IRequest<Pong>;

    private sealed record Silent(Guid Id, string IdempotencyKey) : IRequest, IIdempotentRequest;
}
