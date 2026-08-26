using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using BookHub.App.ViewModels;
using System;
using System.Linq;

namespace BookHub.App.Views;

public partial class MainWindow : Window
{
    private static readonly FilePickerFileType BookFiles = new("EPUB and PDF")
    {
        Patterns = ["*.epub", "*.pdf"],
        MimeTypes = ["application/epub+zip", "application/pdf"]
    };

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void ImportBooksClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Import EPUB or PDF books",
                AllowMultiple = true,
                FileTypeFilter = [BookFiles]
            });

            var localPaths = files
                .Select(file => file.TryGetLocalPath() ?? (file.Path.IsFile ? file.Path.LocalPath : null))
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .Select(path => path!)
                .ToArray();

            await viewModel.ImportBooksAsync(localPaths);
        }
        catch (Exception ex)
        {
            await viewModel.ImportBooksAsync([]);
            viewModel.StatusMessage = $"Unable to open the file picker: {ex.Message}";
        }
    }
}
