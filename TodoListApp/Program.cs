Console.WriteLine("TodoListApp — учебное приложение");
string directory = Environment.GetEnvironmentVariable("TODOLIST_DATA_DIR") ?? Path.Combine(Environment.CurrentDirectory, "data");
try
{
    FileManager.EnsureDataDirectory(directory);
    string profilePath = Path.Combine(directory, "profile.txt");
    string todoPath = Path.Combine(directory, "todo.csv");

    Profile? profile = FileManager.LoadProfile(profilePath);
    if (profile is null)
    {
        profile = ProfileInput.Read();
        if (profile is null)
            return;
        FileManager.SaveProfile(profile, profilePath);
        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
    }

    TodoList todos = FileManager.LoadTodos(todoPath);
    if (!File.Exists(todoPath))
        FileManager.SaveTodos(todos, todoPath);
    AppInfo.Todos = todos;
    AppInfo.CurrentProfile = profile;
    AppInfo.TodoFilePath = todoPath;
    CommandLoop.Run();
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException)
{
    Console.Error.WriteLine($"Ошибка данных: {error.Message}");
    Environment.ExitCode = 1;
}
