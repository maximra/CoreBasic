using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Services
{
    public class MyBackgroundWorker : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            AppLogger.Instance.Information("Background worker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                // Do some work here
                AppLogger.Instance.Information("Running background task at: {time}", DateTimeOffset.Now);
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }

        }
    }
}
