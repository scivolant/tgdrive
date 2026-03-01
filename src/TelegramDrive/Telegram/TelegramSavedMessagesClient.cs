using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TelegramDrive.Abstractions;

namespace TelegramDrive.Telegram;

public sealed class TelegramSavedMessagesClient(
    IOptions<TelegramOptions> options,
    ILogger<TelegramSavedMessagesClient> logger) : ITelegramStorageClient
{
    private readonly TelegramOptions _options = options.Value;

    public Task AuthenticateAsync(CancellationToken cancellationToken)
    {
        if (_options.ApiId == 0 || string.IsNullOrWhiteSpace(_options.ApiHash))
        {
            throw new InvalidOperationException(
                "Telegram.ApiId e Telegram.ApiHash devem ser configurados em appsettings.");
        }

        logger.LogInformation("Autenticação Telegram pendente de implementação (WTelegramClient).");
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<TelegramFileEntry>> ListFilesAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Listagem de arquivos pendente de implementação.");
        IReadOnlyList<TelegramFileEntry> empty = [];
        return Task.FromResult(empty);
    }

    public Task<Stream> OpenReadAsync(string remoteId, CancellationToken cancellationToken)
        => throw new NotImplementedException("Download de arquivo ainda não implementado.");

    public Task<string> UploadAsync(string fileName, Stream content, CancellationToken cancellationToken)
        => throw new NotImplementedException("Upload de arquivo ainda não implementado.");
}
