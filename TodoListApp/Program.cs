namespace TodoListApp;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("TodoList App");
        AppInfo.DataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
        FileManager.EnsureDataDirectory(AppInfo.DataDirectory);
        var profilePath = Path.Combine(AppInfo.DataDirectory, "profile.txt");
        var profilesPath = Path.Combine(AppInfo.DataDirectory, "profiles.csv");
        var todoPath = Path.Combine(AppInfo.DataDirectory, "todo.csv");
        AppInfo.Profiles.AddRange(FileManager.LoadProfiles(profilesPath));
        AppInfo.CurrentProfile = AppInfo.Profiles.FirstOrDefault() ?? FileManager.LoadProfile(profilePath);
        if (AppInfo.Profiles.Count == 0) AppInfo.Profiles.Add(AppInfo.CurrentProfile);
        AppInfo.Todos = FileManager.LoadTodos(todoPath);
        AppInfo.Todos.OnTodoAdded += _ => FileManager.SaveTodos(AppInfo.Todos, todoPath);
        AppInfo.Todos.OnTodoDeleted += _ => FileManager.SaveTodos(AppInfo.Todos, todoPath);
        AppInfo.Todos.OnTodoUpdated += _ => FileManager.SaveTodos(AppInfo.Todos, todoPath);
        AppInfo.Todos.OnStatusChanged += _ => FileManager.SaveTodos(AppInfo.Todos, todoPath);
        if (!File.Exists(profilePath)) FileManager.SaveProfile(AppInfo.CurrentProfile, profilePath);
        FileManager.SaveProfiles(AppInfo.Profiles, profilesPath);
        if (!File.Exists(todoPath)) FileManager.SaveTodos(AppInfo.Todos, todoPath);
        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine();
            if (input is null || input.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;
            if (input.StartsWith("profile", StringComparison.OrdinalIgnoreCase))
            {
                if (input.Contains("--out", StringComparison.OrdinalIgnoreCase) || input.Contains("-o", StringComparison.OrdinalIgnoreCase)) { AppInfo.CurrentProfile = null; AppInfo.CurrentProfileId = null; AppInfo.ResetHistory(); Console.WriteLine("Профиль закрыт."); }
                else Console.WriteLine(AppInfo.CurrentProfile?.GetInfo() ?? "Профиль не выбран.");
                continue;
            }
            AppInfo.ExecuteCommand(CommandParser.Parse(input));
        }
    }
}
