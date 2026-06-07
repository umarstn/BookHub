using BookHub.Application;
using BookHub.Domain;
using VersOne.Epub;
using UglyToad.PdfPig;

namespace BookHub.Infrastructure;

public sealed class FileSystemBookImportService : IBookImportService
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".epub",
        ".pdf"
    };

    public async Task<BookImportResult> ImportAsync(string sourcePath, CancellationToken cancellationToken)
    {
        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException("The selected book file was not found.", sourcePath);
        }

        var extension = Path.GetExtension(sourcePath);
        if (!SupportedExtensions.Contains(extension))
        {
            throw new NotSupportedException("BookHub imports EPUB and PDF files.");
        }

        var format = extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase) ? BookFormat.Pdf : BookFormat.Epub;
        
        // 1. Copy to library
        var safeName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var destination = Path.Combine(GetLibraryFolder(), safeName);

        await using (var source = File.OpenRead(sourcePath))
        await using (var target = File.Create(destination))
        {
            await source.CopyToAsync(target, cancellationToken);
        }

        // 2. Extract metadata
        string title = Path.GetFileNameWithoutExtension(sourcePath);
        string author = "Unknown";
        string? coverPath = null;
        int pageCount = 0;
        int chapterCount = 0;

        if (format == BookFormat.Epub)
        {
            try
            {
                var epub = await EpubReader.ReadBookAsync(destination);
                title = epub.Title ?? title;
                author = epub.Author ?? "Unknown";
                chapterCount = epub.ReadingOrder?.Count ?? 0;
                pageCount = chapterCount * 15; // Rough estimate for EPUB

                if (epub.CoverImage != null)
                {
                    coverPath = await SaveCoverAsync(epub.CoverImage, safeName, cancellationToken);
                }
            }
            catch
            {
                // Fallback to defaults
            }
        }
        else // PDF
        {
            try
            {
                using var pdf = PdfDocument.Open(destination);
                title = pdf.Information.Title ?? title;
                author = pdf.Information.Author ?? "Unknown";
                pageCount = pdf.NumberOfPages;
                chapterCount = 1; // Basic PDF
                
                // PDF cover extraction is complex, skipping for now to focus on stability
                // Future improvement: Render first page using SkiaSharp/Pdfium
            }
            catch
            {
                // Fallback to defaults
            }
        }

        return new BookImportResult(
            ToTitle(title),
            author,
            format,
            destination,
            coverPath,
            Math.Max(pageCount, 1),
            Math.Max(chapterCount, 1));
    }

    private static async Task<string?> SaveCoverAsync(byte[] imageData, string bookFileName, CancellationToken cancellationToken)
    {
        try
        {
            var folder = GetCoversFolder();
            var fileName = Path.ChangeExtension(bookFileName, ".jpg");
            var path = Path.Combine(folder, fileName);
            await File.WriteAllBytesAsync(path, imageData, cancellationToken);
            return path;
        }
        catch
        {
            return null;
        }
    }

    private static string ToTitle(string fileName)
    {
        var words = fileName.Replace('-', ' ').Replace('_', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length == 0
            ? "Untitled Book"
            : string.Join(' ', words.Select(word => char.ToUpperInvariant(word[0]) + word[1..].ToLowerInvariant()));
    }

    private static string GetLibraryFolder()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BookHub", "Library");
        Directory.CreateDirectory(folder);
        return folder;
    }

    private static string GetCoversFolder()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BookHub", "Covers");
        Directory.CreateDirectory(folder);
        return folder;
    }
}
