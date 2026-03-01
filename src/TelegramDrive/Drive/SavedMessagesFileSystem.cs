using Microsoft.Extensions.Logging;
using TelegramDrive.Abstractions;

namespace TelegramDrive.Drive;

public sealed class SavedMessagesFileSystem(
    ITelegramStorageClient telegramStorageClient,
    ILogger<SavedMessagesFileSystem> logger)
{
    public async Task MountAsync(string driveLetter, CancellationToken cancellationToken)
    {
        await telegramStorageClient.AuthenticateAsync(cancellationToken);
        var files = await telegramStorageClient.ListFilesAsync(cancellationToken);

        logger.LogInformation(
            "Montagem da unidade {DriveLetter}: encontrada {FileCount} entradas em Mensagens Salvas.",
            driveLetter,
            files.Count);

        // TODO: integrar Dokan e mapear callbacks de filesystem.
        await Task.Delay(Timeout.Infinite, cancellationToken);
    }
}
