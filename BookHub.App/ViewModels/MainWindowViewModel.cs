using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media;
using BookHub.Application;
using BookHub.Domain;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;

namespace BookHub.App.ViewModels;

public sealed partial class MainWindowViewModel(
    LibraryService library,
    ReaderService reader,
    ISettingsRepository settings,
    ILogger<MainWindowViewModel> logger) : ViewModelBase
{
    public ObservableCollection<BookCardViewModel> Books { get; } = [];
    public IReadOnlyList<BookSortMode> SortModes { get; } =
    [
        BookSortMode.Recent,
        BookSortMode.Title,
        BookSortMode.Author,
        BookSortMode.Progress,
        BookSortMode.Format
    ];

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private BookSortMode selectedSortMode = BookSortMode.Recent;

    [ObservableProperty]
    private BookCardViewModel? selectedBook;

    [ObservableProperty]
    private string statusMessage = "BookHub ready";

    [ObservableProperty]
    private string activeSection = "Library";

    [ObservableProperty]
    private bool isLibraryEmpty;

    [ObservableProperty]
    private bool isImporting;

    [ObservableProperty]
    private string readerTitle = "Select a book";

    [ObservableProperty]
    private string readerBody = "Import EPUB or PDF files, then select a title to start reading.";

    [ObservableProperty]
    private int currentPage = 1;

    [ObservableProperty]
    private int currentChapter = 1;

    [ObservableProperty]
    private int totalPages = 1;

    [ObservableProperty]
    private int totalChapters = 1;

    [ObservableProperty]
    private double percentageRead;

    [ObservableProperty]
    private double fontSize = 18;

    [ObservableProperty]
    private double lineHeight = 1.5;

    [ObservableProperty]
    private ReadingTheme selectedTheme = ReadingTheme.Light;

    [ObservableProperty]
    private bool autoSave = true;

    private string libraryFolder = string.Empty;
    private bool isInitializing;

    [ObservableProperty]
    private double zoom = 1;

    [ObservableProperty]
    private int rotation;

    public string PageProgress => $"Page {CurrentPage} / {TotalPages}";
    public string ChapterProgress => $"Chapter {CurrentChapter} / {TotalChapters}";
    public double ComputedLineHeight => FontSize * LineHeight;
    public IBrush ReaderBackground => SelectedTheme switch
    {
        ReadingTheme.Dark => new SolidColorBrush(Color.Parse("#15171C")),
        ReadingTheme.Sepia => new SolidColorBrush(Color.Parse("#F1E3C8")),
        _ => new SolidColorBrush(Color.Parse("#FFFDF8"))
    };

    public IBrush ReaderForeground => SelectedTheme == ReadingTheme.Dark
        ? new SolidColorBrush(Color.Parse("#F2F4F8"))
        : new SolidColorBrush(Color.Parse("#20242B"));

    public ITransform ReaderTransform => new TransformGroup
    {
        Children = [new ScaleTransform(Zoom, Zoom), new RotateTransform(Rotation)]
    };

    public async Task InitializeAsync()
    {
        isInitializing = true;
        try
        {
            var preferences = await settings.GetReaderPreferencesAsync(default);
            libraryFolder = preferences.LibraryFolder;
            SelectedTheme = preferences.Theme;
            FontSize = preferences.FontSize;
            LineHeight = preferences.LineHeight;
            AutoSave = preferences.AutoSave;
            await RefreshAsync();
        }
        finally
        {
            isInitializing = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        var summaries = await library.GetBooksAsync(SearchText, SelectedSortMode, default);
        Books.Clear();
        foreach (var summary in summaries)
        {
            Books.Add(new BookCardViewModel(summary));
        }

        StatusMessage = $"{Books.Count} book{(Books.Count == 1 ? string.Empty : "s")} in library";
        IsLibraryEmpty = Books.Count == 0;
        SelectedBook ??= Books.FirstOrDefault();
    }

    public async Task ImportBooksAsync(IEnumerable<string> filePaths)
    {
        if (IsImporting)
        {
            return;
        }

        var paths = filePaths
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (paths.Length == 0)
        {
            StatusMessage = "No local EPUB or PDF files were selected";
            return;
        }

        IsImporting = true;
        StatusMessage = $"Importing {paths.Length} book{(paths.Length == 1 ? string.Empty : "s")}...";
        try
        {
            var existingBookIds = Books.Select(book => book.Id).ToHashSet();
            var importedCount = await library.ImportAsync(paths, default);
            StatusMessage = importedCount == paths.Length
                ? $"Imported {importedCount} book{(importedCount == 1 ? string.Empty : "s")}"
                : $"Imported {importedCount} book{(importedCount == 1 ? string.Empty : "s")}; duplicates skipped";
            await RefreshAsync();
            SelectedBook = Books.FirstOrDefault(book => !existingBookIds.Contains(book.Id)) ?? SelectedBook;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Book import failed");
            StatusMessage = ex.Message;
        }
        finally
        {
            IsImporting = false;
        }
    }

    [RelayCommand(CanExecute = nameof(HasSelectedBook))]
    private async Task DeleteSelectedAsync()
    {
        if (SelectedBook is null)
        {
            return;
        }

        await library.DeleteAsync(SelectedBook.Id, default);
        SelectedBook = null;
        await RefreshAsync();
    }

    [RelayCommand(CanExecute = nameof(HasSelectedBook))]
    private Task OpenSelectedBookAsync()
        => OpenSelectedBookAndShowAsync();

    [RelayCommand(CanExecute = nameof(HasOpenBook))]
    private async Task PreviousPageAsync()
    {
        await MoveToPageAsync(CurrentPage - 1);
    }

    [RelayCommand(CanExecute = nameof(HasOpenBook))]
    private async Task NextPageAsync()
    {
        await MoveToPageAsync(CurrentPage + 1);
    }

    [RelayCommand(CanExecute = nameof(HasOpenBook))]
    private async Task AddBookmarkAsync()
    {
        if (SelectedBook is null)
        {
            return;
        }

        await reader.AddBookmarkAsync(SelectedBook.Id, $"Page {CurrentPage}", CurrentPage, CurrentChapter, default);
        StatusMessage = "Bookmark saved";
    }

    [RelayCommand(CanExecute = nameof(HasOpenBook))]
    private async Task AddNoteAsync()
    {
        if (SelectedBook is null)
        {
            return;
        }

        await reader.AddAnnotationAsync(
            SelectedBook.Id,
            AnnotationKind.Note,
            $"Reading note at page {CurrentPage}",
            null,
            CurrentPage,
            CurrentChapter,
            default);
        StatusMessage = "Annotation saved";
    }

    [RelayCommand]
    private async Task ToggleThemeAsync()
    {
        SelectedTheme = SelectedTheme switch
        {
            ReadingTheme.Light => ReadingTheme.Dark,
            ReadingTheme.Dark => ReadingTheme.Sepia,
            _ => ReadingTheme.Light
        };
        await SavePreferencesAsync();
    }

    [RelayCommand]
    private void ShowLibrary()
    {
        ActiveSection = "Library";
        StatusMessage = $"{Books.Count} book{(Books.Count == 1 ? string.Empty : "s")} in library";
    }

    [RelayCommand]
    private void ShowEpubReader()
    {
        ActiveSection = "EPUB Reader";
        SelectFirstBook(BookFormat.Epub);
    }

    [RelayCommand]
    private void ShowPdfReader()
    {
        ActiveSection = "PDF Reader";
        SelectFirstBook(BookFormat.Pdf);
    }

    [RelayCommand]
    private void ShowBookmarks()
    {
        ActiveSection = "Bookmarks";
        StatusMessage = SelectedBook is null
            ? "Select a book to manage bookmarks"
            : $"Bookmarks for {SelectedBook.Title}";
    }

    [RelayCommand]
    private void ShowAnnotations()
    {
        ActiveSection = "Annotations";
        StatusMessage = SelectedBook is null
            ? "Select a book to manage annotations"
            : $"Annotations for {SelectedBook.Title}";
    }

    [RelayCommand]
    private void ShowSettings()
    {
        ActiveSection = "Settings";
        StatusMessage = "Reader settings are available in the details panel";
    }

    [RelayCommand]
    private void ZoomIn()
    {
        Zoom = Math.Min(2.5, Zoom + 0.1);
    }

    [RelayCommand]
    private void ZoomOut()
    {
        Zoom = Math.Max(0.5, Zoom - 0.1);
    }

    [RelayCommand]
    private void Rotate()
    {
        Rotation = (Rotation + 90) % 360;
    }

    partial void OnSearchTextChanged(string value)
    {
        _ = ExecuteSafelyAsync(RefreshAsync, "Unable to refresh the library");
    }

    partial void OnSelectedSortModeChanged(BookSortMode value)
    {
        _ = ExecuteSafelyAsync(RefreshAsync, "Unable to refresh the library");
    }

    partial void OnSelectedBookChanged(BookCardViewModel? value)
    {
        DeleteSelectedCommand.NotifyCanExecuteChanged();
        OpenSelectedBookCommand.NotifyCanExecuteChanged();
        PreviousPageCommand.NotifyCanExecuteChanged();
        NextPageCommand.NotifyCanExecuteChanged();
        AddBookmarkCommand.NotifyCanExecuteChanged();
        AddNoteCommand.NotifyCanExecuteChanged();
        _ = ExecuteSafelyAsync(() => OpenSelectedAsync(value), "Unable to open the selected book");
    }

    partial void OnCurrentPageChanged(int value)
    {
        OnPropertyChanged(nameof(PageProgress));
    }

    partial void OnCurrentChapterChanged(int value)
    {
        OnPropertyChanged(nameof(ChapterProgress));
    }

    partial void OnTotalPagesChanged(int value)
    {
        OnPropertyChanged(nameof(PageProgress));
    }

    partial void OnTotalChaptersChanged(int value)
    {
        OnPropertyChanged(nameof(ChapterProgress));
    }

    partial void OnFontSizeChanged(double value)
    {
        OnPropertyChanged(nameof(ComputedLineHeight));
        if (!isInitializing)
        {
            _ = ExecuteSafelyAsync(SavePreferencesAsync, "Unable to save reader preferences");
        }
    }

    partial void OnLineHeightChanged(double value)
    {
        OnPropertyChanged(nameof(ComputedLineHeight));
        if (!isInitializing)
        {
            _ = ExecuteSafelyAsync(SavePreferencesAsync, "Unable to save reader preferences");
        }
    }

    partial void OnSelectedThemeChanged(ReadingTheme value)
    {
        OnPropertyChanged(nameof(ReaderBackground));
        OnPropertyChanged(nameof(ReaderForeground));
    }

    partial void OnAutoSaveChanged(bool value)
    {
        if (!isInitializing)
        {
            _ = ExecuteSafelyAsync(SavePreferencesAsync, "Unable to save reader preferences");
        }
    }

    partial void OnZoomChanged(double value)
    {
        OnPropertyChanged(nameof(ReaderTransform));
    }

    partial void OnRotationChanged(int value)
    {
        OnPropertyChanged(nameof(ReaderTransform));
    }

    private void SelectFirstBook(BookFormat format)
    {
        var book = Books.FirstOrDefault(item => item.Format == format);
        if (book is null)
        {
            StatusMessage = $"No {format} books in library";
            return;
        }

        SelectedBook = book;
    }

    private async Task OpenSelectedAsync(BookCardViewModel? book)
    {
        if (book is null)
        {
            ReaderTitle = "Select a book";
            ReaderBody = "Import EPUB or PDF files, then select a title to start reading.";
            return;
        }

        var snapshot = await reader.OpenAsync(book.Id, default);
        if (snapshot is null)
        {
            return;
        }

        ReaderTitle = snapshot.Title;
        ReaderBody = snapshot.Body;
        CurrentPage = snapshot.Page;
        CurrentChapter = snapshot.Chapter;
        TotalPages = snapshot.TotalPages;
        TotalChapters = snapshot.TotalChapters;
        PercentageRead = snapshot.PercentageRead;
        StatusMessage = $"Opened {snapshot.Title}";
    }

    private async Task MoveToPageAsync(int page)
    {
        if (SelectedBook is null)
        {
            return;
        }

        CurrentPage = Math.Clamp(page, 1, TotalPages);
        CurrentChapter = Math.Clamp((int)Math.Ceiling(CurrentPage / Math.Max(TotalPages / (double)TotalChapters, 1)), 1, TotalChapters);
        PercentageRead = Math.Round(CurrentPage / (double)Math.Max(TotalPages, 1) * 100, 1);

        if (AutoSave)
        {
            await reader.SaveProgressAsync(SelectedBook.Id, CurrentPage, CurrentChapter, TotalPages, default);
        }

        var snapshot = await reader.OpenAsync(SelectedBook.Id, default, CurrentPage, CurrentChapter);
        if (snapshot is not null)
        {
            ReaderBody = snapshot.Body;
        }
    }

    private bool HasSelectedBook()
        => SelectedBook is not null;

    private bool HasOpenBook()
        => SelectedBook is not null;

    private async Task OpenSelectedBookAndShowAsync()
    {
        if (SelectedBook is null)
        {
            return;
        }

        ActiveSection = SelectedBook.Format == BookFormat.Epub ? "EPUB Reader" : "PDF Reader";
        await OpenSelectedAsync(SelectedBook);
    }

    private Task SavePreferencesAsync()
        => settings.SaveReaderPreferencesAsync(
            new ReaderPreferences(SelectedTheme, "Inter", FontSize, LineHeight, libraryFolder, AutoSave),
            default);

    private async Task ExecuteSafelyAsync(Func<Task> operation, string failureMessage)
    {
        try
        {
            await operation();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{FailureMessage}", failureMessage);
            StatusMessage = $"{failureMessage}: {ex.Message}";
        }
    }
}
