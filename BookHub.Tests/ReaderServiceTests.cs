using BookHub.Application;
using BookHub.Domain;

namespace BookHub.Tests;

public sealed class ReaderServiceTests
{
    [Fact]
    public async Task OpenAsync_ReturnsSavedProgressAndContent()
    {
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book",
            FilePath = "test.epub",
            PageCount = 200,
            ChapterCount = 10,
            ReadingProgress = new ReadingProgress
            {
                LastPage = 42,
                LastChapter = 3,
                PercentageRead = 21
            }
        };
        var repository = new FakeBookRepository(book);
        var service = new ReaderService(repository, new FakeContentProvider("Chapter text"));

        var snapshot = await service.OpenAsync(book.Id, default);

        Assert.NotNull(snapshot);
        Assert.Equal(book.Id, snapshot.BookId);
        Assert.Equal(42, snapshot.Page);
        Assert.Equal(3, snapshot.Chapter);
        Assert.Equal(21, snapshot.PercentageRead);
        Assert.Equal("Chapter text", snapshot.Body);
    }

    [Fact]
    public async Task SaveProgressAsync_ClampsPageAndCalculatesPercentage()
    {
        var book = new Book { Id = Guid.NewGuid() };
        var repository = new FakeBookRepository(book);
        var service = new ReaderService(repository, new FakeContentProvider(string.Empty));

        await service.SaveProgressAsync(book.Id, 250, 0, 200, default);

        Assert.Equal(book.Id, repository.SavedBookId);
        Assert.Equal(200, repository.SavedPage);
        Assert.Equal(1, repository.SavedChapter);
        Assert.Equal(100, repository.SavedPercentage);
    }

    private sealed class FakeContentProvider(string content) : IBookContentProvider
    {
        public Task<string> GetContentAsync(string filePath, BookFormat format, int page, int chapter, CancellationToken cancellationToken)
            => Task.FromResult(content);
    }

    private sealed class FakeBookRepository(Book book) : IBookRepository
    {
        public Guid? SavedBookId { get; private set; }
        public int SavedPage { get; private set; }
        public int SavedChapter { get; private set; }
        public double SavedPercentage { get; private set; }

        public Task<IReadOnlyList<BookSummary>> SearchAsync(string searchText, BookSortMode sortMode, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<BookSummary>>([]);

        public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult<Book?>(id == book.Id ? book : null);

        public Task<Book> AddAsync(Book value, string authorName, CancellationToken cancellationToken)
            => Task.FromResult(value);

        public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
            => Task.CompletedTask;

        public Task SaveProgressAsync(Guid bookId, int page, int chapter, double percentageRead, CancellationToken cancellationToken)
        {
            SavedBookId = bookId;
            SavedPage = page;
            SavedChapter = chapter;
            SavedPercentage = percentageRead;
            return Task.CompletedTask;
        }

        public Task AddBookmarkAsync(Guid bookId, string title, int page, int chapter, CancellationToken cancellationToken)
            => Task.CompletedTask;

        public Task AddAnnotationAsync(Guid bookId, AnnotationKind kind, string content, string? selectedText, int page, int chapter, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }
}