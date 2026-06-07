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
            using (var seedScope = Program.AppHost.Services.CreateScope())
            {
                seedScope.ServiceProvider.GetRequiredService<DatabaseSeeder>()
                    .InitializeAsync(default)
                    .GetAwaiter()
                    .GetResult();
            }

            windowScope = Program.AppHost.Services.CreateScope();
            var viewModel = windowScope.ServiceProvider.GetRequiredService<MainWindowViewModel>();
            viewModel.InitializeCommand.Execute(null);

            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel
            };
            desktop.Exit += (_, _) => windowScope.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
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
