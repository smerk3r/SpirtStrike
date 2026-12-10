namespace SpirtStrike.Core;

public static class AppPaths
{
    public static string Root => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SpirtStrike");
    public static string Settings => Path.Combine(Root, "settings.json");
    public static string Statistics => Path.Combine(Root, "stats.json");
    public static string Logs => Path.Combine(Root, "Logs");
    public static string Screenshots => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "SpirtStrike");
    public static void EnsureCreated()
    {
        Directory.CreateDirectory(Root);
        Directory.CreateDirectory(Logs);
        Directory.CreateDirectory(Screenshots);
    }
}