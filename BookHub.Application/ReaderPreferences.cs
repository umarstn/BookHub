using BookHub.Domain;

namespace BookHub.Application;

public sealed record ReaderPreferences(
    ReadingTheme Theme,
    string FontFamily,
    double FontSize,
    double LineHeight,
    string LibraryFolder,
    bool AutoSave);
