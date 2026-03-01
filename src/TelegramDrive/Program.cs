using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TelegramDrive.Abstractions;
using TelegramDrive.Drive;
using TelegramDrive.Telegram;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<TelegramOptions>()
    .Bind(builder.Configuration.GetSection("Telegram"));

builder.Services.AddSingleton<ITelegramStorageClient, TelegramSavedMessagesClient>();
builder.Services.AddSingleton<SavedMessagesFileSystem>();
builder.Services.AddHostedService<DriveMountWorker>();

var host = builder.Build();
await host.RunAsync();
