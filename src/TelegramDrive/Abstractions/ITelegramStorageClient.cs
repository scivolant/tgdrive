namespace TelegramDrive.Abstractions;

public interface ITelegramStorageClient
{
    Task AuthenticateAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<TelegramFileEntry>> ListFilesAsync(CancellationToken cancellationToken);
    Task<Stream> OpenReadAsync(string remoteId, CancellationToken cancellationToken);
    Task<string> UploadAsync(string fileName, Stream content, CancellationToken cancellationToken);
}

public sealed record TelegramFileEntry(
    string Id,
    string Name,
    long Length,
    DateTimeOffset LastWriteTimeUtc
);
