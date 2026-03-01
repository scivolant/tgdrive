using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TelegramDrive.Drive;

public sealed class DriveMountWorker(
    SavedMessagesFileSystem fileSystem,
    ILogger<DriveMountWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        const string driveLetter = "T";

        try
        {
            await fileSystem.MountAsync(driveLetter, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Desmontando unidade virtual.");
        }
    }
}
