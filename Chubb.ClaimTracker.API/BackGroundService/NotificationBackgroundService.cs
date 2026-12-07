using Chubb.ClaimTracker.Business.Interfaces;
using Chubb.ClaimTracker.Business.Options;
using Microsoft.Extensions.Options;

namespace Chubb.ClaimTracker.API.BackgroundServices
{
    public class NotificationBackgroundService
        : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        private readonly ILogger<NotificationBackgroundService>
            _logger;

        private readonly NotificationProcessingOptions _options;

        public NotificationBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<NotificationBackgroundService> logger,
            IOptions<NotificationProcessingOptions> options)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _options = options.Value;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Notification background service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await using var scope =
                        _scopeFactory.CreateAsyncScope();

                    var notificationService =
                        scope.ServiceProvider
                            .GetRequiredService<
                                INotificationProcessingService>();

                    await notificationService
                        .ProcessPendingNotificationsAsync(
                            stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        "Notification processing failed. " +
                        "Exception type: {ExceptionType}",
                        ex.GetType().Name);
                }

                try
                {
                    await Task.Delay(
                        TimeSpan.FromSeconds(
                            _options.PollingIntervalSeconds),
                        stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }

            _logger.LogInformation(
                "Notification background service stopped.");
        }
    }
}