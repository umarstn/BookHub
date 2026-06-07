using Avalonia;
using BookHub.Application;
using BookHub.App.ViewModels;
using BookHub.Infrastructure;
using BookHub.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;

namespace BookHub.App;

internal static class Program
{
    public static IHost AppHost { get; private set; } = null!;

    [STAThread]
    public static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                path: System.IO.Path.Combine(BookHubPaths.LogsFolder, "bookhub-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14)
            .CreateLogger();

        AppHost = Host.CreateDefaultBuilder(args)
            .UseSerilog()
            .ConfigureServices(services =>
            {
                services.AddBookHubPersistence();
                services.AddSingleton<IBookImportService, FileSystemBookImportService>();
                services.AddSingleton<IBookContentProvider, BookContentProvider>();
                services.AddScoped<LibraryService>();
                services.AddScoped<ReaderService>();
                services.AddScoped<MainWindowViewModel>();
            })
            .Build();

        try
        {
            AppHost.Start();
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        finally
        {
            AppHost.Dispose();
            Log.CloseAndFlush();
        }
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
