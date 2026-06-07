# Architecture Overview

BookHub follows **Clean Architecture** principles and the **Repository Pattern** to ensure maintainability and testability.

## Project Structure
- **BookHub.Domain:** Core entities (Book, Author, ReadingProgress, etc.) and logic. No external dependencies.
- **BookHub.Application:** Business logic, service interfaces (IBookRepository, IBookContentProvider), and use cases (LibraryService, ReaderService).
- **BookHub.Infrastructure:** Implementations of application interfaces using external libraries (VersOne.Epub, PdfPig) for file parsing and content extraction.
- **BookHub.Persistence:** EF Core implementation of repositories using SQLite.
- **BookHub.App:** Avalonia UI project following the MVVM pattern.

## Design Patterns
- **MVVM:** Separation of UI logic from business logic using CommunityToolkit.Mvvm.
- **Dependency Injection:** Services are managed via the standard .NET DI container.
- **SOLID:** Adherence to single responsibility, open/closed, and dependency inversion principles.
