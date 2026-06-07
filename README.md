# BookHub

BookHub is a modern digital library and reader for Windows, built with .NET 10 and Avalonia UI. It provides a clean, Fluent Design interface for managing and reading EPUB and PDF files.

## Features
- **Library Management:** Import, search, and sort your digital collection.
- **EPUB Reader:** Support for EPUB2/EPUB3 with customizable typography and themes (Light, Dark, Sepia).
- **PDF Reader:** View PDF documents with navigation and progress tracking.
- **Metadata Extraction:** Automatically extracts Title, Author, and Covers from files.
- **Reading Progress:** Saves your place automatically across all books.
- **Annotations:** Add bookmarks and notes to your favorite passages.

## Tech Stack
- **Language:** C# 13 / .NET 10
- **UI Framework:** Avalonia UI (MVVM)
- **Database:** SQLite with Entity Framework Core
- **Parsing:** VersOne.Epub, PdfPig
- **Logging:** Serilog

## Documentation
- [Installation Guide](INSTALLATION.md)
- [Architecture Overview](ARCHITECTURE.md)
- [Contributing](CONTRIBUTING.md)
