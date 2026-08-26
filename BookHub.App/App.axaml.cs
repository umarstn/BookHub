using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using BookHub.App.ViewModels;
using BookHub.App.Views;
using BookHub.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BookHub.App;

public partial class App : Avalonia.Application
{
    private IServiceScope? windowScope;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // BindingPlugins.DataValidators.RemoveAt(0);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            windowScope = Program.AppHost.Services.CreateScope();
            var viewModel = windowScope.ServiceProvider.GetRequiredService<MainWindowViewModel>();

            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel
            };
            desktop.Exit += (_, _) => windowScope.Dispose();
            _ = InitializeApplicationAsync(viewModel);
        }

        base.OnFrameworkInitializationCompleted();
    }


    private static async Task InitializeApplicationAsync(MainWindowViewModel viewModel)
    {
        try
        {
            using var seedScope = Program.AppHost.Services.CreateScope();
            await seedScope.ServiceProvider.GetRequiredService<DatabaseSeeder>()
                .InitializeAsync(default);
            await viewModel.InitializeAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "BookHub startup initialization failed");
            viewModel.StatusMessage = $"BookHub could not load the library: {ex.Message}";
        }
    }
    public override void RegisterServices()
    {
        base.RegisterServices();
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            Log.Fatal(args.ExceptionObject as Exception, "Unhandled BookHub exception");
        };
    }
}
