using System;
using System.IO;
using Avalonia.Media.Imaging;
using BookHub.Application;
using BookHub.Domain;

namespace BookHub.App.ViewModels;

public sealed class BookCardViewModel
{
    private readonly BookSummary _summary;

    public BookCardViewModel(BookSummary summary)
    {
        _summary = summary;
        if (!string.IsNullOrEmpty(summary.CoverPath) && File.Exists(summary.CoverPath))
        {
            try
            {
                Cover = new Bitmap(summary.CoverPath);
            }
            catch
            {
                // Fallback to null if image is corrupt
            }
        }
    }

    public Guid Id => _summary.Id;
    public string Title => _summary.Title;
    public string Author => _summary.Author;
    public BookFormat Format => _summary.Format;
    public string FormatText => _summary.Format.ToString().ToUpperInvariant();
    public string ProgressText => $"{_summary.PercentageRead:0.#}%";
    public string Location => _summary.FilePath;
    public int LastPage => _summary.LastPage;
    public int LastChapter => _summary.LastChapter;
    public int PageCount => _summary.PageCount;
    public int ChapterCount => _summary.ChapterCount;
    public DateTimeOffset ImportedAt => _summary.ImportedAt;
    public Bitmap? Cover { get; }
}
