namespace BookHub.Application;

public interface ISettingsRepository
{
    Task<ReaderPreferences> GetReaderPreferencesAsync(CancellationToken cancellationToken);
    Task SaveReaderPreferencesAsync(ReaderPreferences preferences, CancellationToken cancellationToken);
}
