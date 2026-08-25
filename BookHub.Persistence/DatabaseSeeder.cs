using BookHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookHub.Persistence;

public sealed class DatabaseSeeder(BookHubDbContext db)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        // For initial development, EnsureCreated ensures the DB and tables exist.
        // We will move to full Migrations in the next phase.
        await db.Database.EnsureCreatedAsync(cancellationToken);

        if (!await db.Users.AnyAsync(cancellationToken))
        {
            db.Users.Add(new User { Id = Guid.NewGuid(), DisplayName = "BookHub Reader" });
        }

        if (!await db.Settings.AnyAsync(cancellationToken))
        {
            db.Settings.AddRange(
                new Setting { Key = "reader.theme", Value = ReadingTheme.Light.ToString() },
                new Setting { Key = "reader.fontFamily", Value = "Inter" },
                new Setting { Key = "reader.fontSize", Value = "18" },
                new Setting { Key = "reader.lineHeight", Value = "1.5" },
                new Setting { Key = "reader.autoSave", Value = "True" },
                new Setting { Key = "library.folder", Value = BookHubPaths.LibraryFolder });
        }

        if (!await db.Books.AnyAsync(cancellationToken))
        {
            var author = new Author { Name = "BookHub Demo" };
            var epub = new Book
            {
                Title = "Designing Calm Reading Systems",
                Subtitle = "Demo EPUB",
                Description = "A seeded EPUB-style title used to validate the BookHub library and reader workflow.",
                FilePath = Path.Combine(BookHubPaths.LibraryFolder, "designing-calm-reading-systems.epub"),
                Format = BookFormat.Epub,
                PageCount = 240,
                ChapterCount = 12,
                Publisher = "BookHub Press",
                ReadingProgress = new ReadingProgress { LastPage = 48, LastChapter = 3, PercentageRead = 20 }
            };
            var pdf = new Book
            {
                Title = "Modern Desktop UX Notes",
                Subtitle = "Demo PDF",
                Description = "A seeded PDF-style document used to validate page navigation and annotations.",
                FilePath = Path.Combine(BookHubPaths.LibraryFolder, "modern-desktop-ux-notes.pdf"),
                Format = BookFormat.Pdf,
                PageCount = 96,
                ChapterCount = 8,
                Publisher = "BookHub Press",
                ReadingProgress = new ReadingProgress { LastPage = 12, LastChapter = 1, PercentageRead = 12.5 }
            };

            epub.Authors.Add(new BookAuthor { Book = epub, Author = author });
            pdf.Authors.Add(new BookAuthor { Book = pdf, Author = author });
            epub.Bookmarks.Add(new Bookmark { Title = "Typography baseline", Page = 48, Chapter = 3 });
            pdf.Annotations.Add(new Annotation { Kind = AnnotationKind.Highlight, Content = "Validate PDF navigation controls.", Page = 12, Chapter = 1 });
            db.Books.AddRange(epub, pdf);
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
