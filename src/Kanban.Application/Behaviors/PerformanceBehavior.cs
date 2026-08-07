using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kanban.Application.Behaviors;

public sealed class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
    private readonly PerformanceOptions _options;

    public PerformanceBehavior(
        ILogger<PerformanceBehavior<TRequest, TResponse>> logger,
        IOptions<PerformanceOptions> options)
    {
        _logger = logger;
        _options = options.Value;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        var response = await next().ConfigureAwait(false);

        stopwatch.Stop();

        if (stopwatch.ElapsedMilliseconds > _options.SlowRequestThresholdMs)
        {
            _logger.LogWarning(
                "{RequestName} tardo {ElapsedMilliseconds} ms, por encima del umbral de {ThresholdMs} ms",
                typeof(TRequest).Name,
                stopwatch.ElapsedMilliseconds,
                _options.SlowRequestThresholdMs);
        }

        return response;
    }
}
