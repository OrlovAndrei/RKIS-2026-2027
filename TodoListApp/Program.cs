Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("TodoListApp — учебное приложение");
string directory = Environment.GetEnvironmentVariable("TODOLIST_DATA_DIR") ?? Path.Combine(Environment.CurrentDirectory, "data");

try
{
    FileManager.EnsureDataDirectory(directory);
    using var sessionLock = new FileStream(Path.Combine(directory, ".lock"),
        FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);

    string profilesPath = Path.Combine(directory, "profile.csv");
    AppInfo.Profiles = FileManager.LoadProfiles(profilesPath);
    if (!File.Exists(profilesPath))
        FileManager.SaveProfiles(AppInfo.Profiles, profilesPath);

    while (ProfileInput.Select(directory, profilesPath))
    {
        if (CommandLoop.Run())
            break;
    }
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException)
{
    Console.Error.WriteLine($"Ошибка данных: {error.Message}");
    Environment.ExitCode = 1;
}
