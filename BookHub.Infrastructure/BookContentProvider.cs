using BookHub.Application;
using BookHub.Domain;
using VersOne.Epub;
using UglyToad.PdfPig;
using System.Text.RegularExpressions;

namespace BookHub.Infrastructure;

public sealed class BookContentProvider : IBookContentProvider
{
    public async Task<string> GetContentAsync(string filePath, BookFormat format, int page, int chapter, CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Book file not found.", filePath);
        }

        if (format == BookFormat.Epub)
        {
            return await ExtractEpubContentAsync(filePath, chapter);
        }
        else
        {
            return ExtractPdfContent(filePath, page);
        }
    }

    private static async Task<string> ExtractEpubContentAsync(string filePath, int chapterNumber)
    {
        var epub = await EpubReader.ReadBookAsync(filePath);
        var index = Math.Clamp(chapterNumber - 1, 0, epub.ReadingOrder.Count - 1);
        var chapter = epub.ReadingOrder[index];
        return HtmlToPlainText(chapter.Content);
    }

    private static string ExtractPdfContent(string filePath, int pageNumber)
    {
        using var pdf = PdfDocument.Open(filePath);
        var index = Math.Clamp(pageNumber, 1, pdf.NumberOfPages);
        var text = pdf.GetPage(index).Text.Trim();
        if (!string.IsNullOrWhiteSpace(text))
        {
            return text;
        }

        for (var candidate = 1; candidate <= pdf.NumberOfPages; candidate++)
        {
            text = pdf.GetPage(candidate).Text.Trim();
            if (!string.IsNullOrWhiteSpace(text))
            {
                return $"Page {candidate}\n\n{text}";
            }
        }

        return "This PDF contains no extractable text. It may be scanned or image-only.";
    }

    private static string HtmlToPlainText(string html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;

        // Simple regex-based HTML tag removal
        var result = Regex.Replace(html, "<.*?>", string.Empty);
        result = Regex.Replace(result, @"\s+", " ");
        return result.Trim();
    }
}
