using BookHub.Application;
using BookHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookHub.Persistence;

public sealed class SettingsRepository(BookHubDbContext db) : ISettingsRepository
{
    private const string ThemeKey = "reader.theme";
    private const string FontFamilyKey = "reader.fontFamily";
    private const string FontSizeKey = "reader.fontSize";
    private const string LineHeightKey = "reader.lineHeight";
    private const string LibraryFolderKey = "library.folder";
    private const string AutoSaveKey = "reader.autoSave";

    public async Task<ReaderPreferences> GetReaderPreferencesAsync(CancellationToken cancellationToken)
    {
        var settings = await db.Settings.AsNoTracking().ToDictionaryAsync(item => item.Key, item => item.Value, cancellationToken);

        return new ReaderPreferences(
            Enum.TryParse<ReadingTheme>(settings.GetValueOrDefault(ThemeKey), out var theme) ? theme : ReadingTheme.Light,
            settings.GetValueOrDefault(FontFamilyKey) ?? "Inter",
            double.TryParse(settings.GetValueOrDefault(FontSizeKey), out var fontSize) ? fontSize : 18,
            double.TryParse(settings.GetValueOrDefault(LineHeightKey), out var lineHeight) ? lineHeight : 1.5,
            settings.GetValueOrDefault(LibraryFolderKey) ?? BookHubPaths.LibraryFolder,
            bool.TryParse(settings.GetValueOrDefault(AutoSaveKey), out var autoSave) ? autoSave : true);
    }

    public async Task SaveReaderPreferencesAsync(ReaderPreferences preferences, CancellationToken cancellationToken)
    {
        await UpsertAsync(ThemeKey, preferences.Theme.ToString(), cancellationToken);
        await UpsertAsync(FontFamilyKey, preferences.FontFamily, cancellationToken);
        await UpsertAsync(FontSizeKey, preferences.FontSize.ToString("0.##"), cancellationToken);
        await UpsertAsync(LineHeightKey, preferences.LineHeight.ToString("0.##"), cancellationToken);
        await UpsertAsync(LibraryFolderKey, preferences.LibraryFolder, cancellationToken);
        await UpsertAsync(AutoSaveKey, preferences.AutoSave.ToString(), cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task UpsertAsync(string key, string value, CancellationToken cancellationToken)
    {
        var setting = await db.Settings.FirstOrDefaultAsync(item => item.Key == key, cancellationToken);
        if (setting is null)
        {
            db.Settings.Add(new Setting { Key = key, Value = value });
            return;
        }

        setting.Value = value;
    }
}
