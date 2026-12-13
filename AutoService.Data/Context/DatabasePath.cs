namespace AutoService.Data.Context;

public static class DatabasePath
{
    private const string DatabaseFolder = "AutoService";
    private const string DatabaseFile = "autoservice.db";

    public static string GetDatabasePath()
    {
        string localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        string directory = Path.Combine(
            localAppData,
            DatabaseFolder);

        Directory.CreateDirectory(directory);

        return Path.Combine(directory, DatabaseFile);
    }
}