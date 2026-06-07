using BookHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookHub.Persistence;

public sealed class BookHubDbContext(DbContextOptions<BookHubDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();
    public DbSet<ReadingProgress> ReadingProgress => Set<ReadingProgress>();
    public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
    public DbSet<Annotation> Annotations => Set<Annotation>();
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(book => book.Id);
            entity.Property(book => book.Title).HasMaxLength(240).IsRequired();
            entity.Property(book => book.FilePath).HasMaxLength(1024).IsRequired();
            entity.Property(book => book.Language).HasMaxLength(16).IsRequired();
            entity.Property(book => book.Publisher).HasMaxLength(240).IsRequired();
            entity.HasOne(book => book.ReadingProgress)
                .WithOne(progress => progress.Book)
                .HasForeignKey<ReadingProgress>(progress => progress.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(author => author.Id);
            entity.Property(author => author.Name).HasMaxLength(240).IsRequired();
            entity.HasIndex(author => author.Name).IsUnique();
        });

        modelBuilder.Entity<BookAuthor>(entity =>
        {
            entity.HasKey(link => new { link.BookId, link.AuthorId });
            entity.HasOne(link => link.Book).WithMany(book => book.Authors).HasForeignKey(link => link.BookId);
            entity.HasOne(link => link.Author).WithMany(author => author.Books).HasForeignKey(link => link.AuthorId);
        });

        modelBuilder.Entity<ReadingProgress>(entity =>
        {
            entity.HasKey(progress => progress.Id);
            entity.HasIndex(progress => progress.BookId).IsUnique();
        });

        modelBuilder.Entity<Bookmark>(entity =>
        {
            entity.HasKey(bookmark => bookmark.Id);
            entity.Property(bookmark => bookmark.Title).HasMaxLength(240).IsRequired();
        });

        modelBuilder.Entity<Annotation>(entity =>
        {
            entity.HasKey(annotation => annotation.Id);
            entity.Property(annotation => annotation.Content).HasMaxLength(4000).IsRequired();
            entity.Property(annotation => annotation.SelectedText).HasMaxLength(4000);
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(setting => setting.Id);
            entity.Property(setting => setting.Key).HasMaxLength(120).IsRequired();
            entity.Property(setting => setting.Value).HasMaxLength(2048).IsRequired();
            entity.HasIndex(setting => setting.Key).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.DisplayName).HasMaxLength(160).IsRequired();
        });
    }
}
