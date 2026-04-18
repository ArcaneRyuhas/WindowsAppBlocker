using AppBlocker.Service.Infrastructure;
using AppBlocker.Service.Domain;

namespace AppBlocker.Service;

public class Worker(ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        jsonReader reader = new jsonReader();
        List<BlockedApplication> blockedApps = reader.readJsonFile("Helpers/BlockedApps.json");
        int iterator = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                logger.LogInformation("BlockedApplication = {name}", blockedApps[iterator].Name);
            }

            if(iterator >= blockedApps.Count - 1)
            {
                iterator = 0;
            }
            else
            {
                iterator++;
            }

            await Task.Delay(5000, stoppingToken);
        }
    }
}
