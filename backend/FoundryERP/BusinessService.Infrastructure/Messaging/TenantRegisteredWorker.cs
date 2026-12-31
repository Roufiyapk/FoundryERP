
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BusinessService.Infrastructure.Messaging;

public class TenantRegisteredWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TenantRegisteredWorker> _logger;

    public TenantRegisteredWorker(
        IServiceProvider serviceProvider,
        ILogger<TenantRegisteredWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();

            var consumer = scope.ServiceProvider
                .GetRequiredService<TenantRegisteredConsumer>();

            await consumer.StartAsync(stoppingToken);

            _logger.LogInformation(
                "TenantRegistered consumer started successfully.");

            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "TenantRegistered consumer stopped.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "TenantRegistered consumer failed to start.");
            throw;
        }
    }
}
