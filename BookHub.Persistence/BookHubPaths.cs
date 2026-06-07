namespace BookHub.Persistence;

public static class BookHubPaths
{
    public static string AppDataFolder
    {
        get
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BookHub");
            Directory.CreateDirectory(folder);
            return folder;
        }
    }

    public static string LibraryFolder
    {
        get
        {
            var folder = Path.Combine(AppDataFolder, "Library");
            Directory.CreateDirectory(folder);
            return folder;
        }
    }

    public static string LogsFolder
    {
        get
        {
            var folder = Path.Combine(AppDataFolder, "Logs");
            Directory.CreateDirectory(folder);
            return folder;
        }
    }

    public static string DatabasePath => Path.Combine(AppDataFolder, "bookhub.db");
}
