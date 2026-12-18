namespace TodoList;
internal static class Program
{
    private static string? Prompt(string text) { Console.Write(text); return Console.ReadLine(); }
    private static bool LoginOrRegister()
    {
        string? choice = Prompt("Войти в существующий профиль? [y/n] ");
        if (choice is null) { AppInfo.ShouldExit = true; return false; }
        if (choice.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
        {
            string? login = Prompt("Логин: "); string? password = Prompt("Пароль: ");
            if (login is null || password is null) { AppInfo.ShouldExit = true; return false; }
            var profile = AppInfo.Profiles.FirstOrDefault(p => p.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase));
            if (profile is null || !FileManager.VerifyPassword(password, profile.Password)) { Console.WriteLine("Неверный логин или пароль."); return false; }
            OpenProfile(profile); return true;
        }
        if (!choice.Trim().Equals("n", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("Введите y или n."); return false; }
        string? newLogin = Prompt("Логин: "); string? newPassword = Prompt("Пароль: "); string? first = Prompt("Имя: "); string? last = Prompt("Фамилия: "); string? year = Prompt("Год рождения: ");
        if (newLogin is null || newPassword is null || first is null || last is null || year is null) { AppInfo.ShouldExit = true; return false; }
        newLogin = newLogin.Trim();
        if (string.IsNullOrWhiteSpace(newLogin) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last) || !int.TryParse(year, out int birthYear) || birthYear < 1900 || birthYear > DateTime.Now.Year) { Console.WriteLine("Проверьте данные профиля."); return false; }
        if (AppInfo.Profiles.Any(p => p.Login.Equals(newLogin, StringComparison.OrdinalIgnoreCase))) { Console.WriteLine("Такой логин уже существует."); return false; }
        var created = new Profile { Id = Guid.NewGuid(), Login = newLogin, Password = FileManager.HashPassword(newPassword), FirstName = first, LastName = last, BirthYear = birthYear };
        AppInfo.Profiles.Add(created); FileManager.SaveProfiles(AppInfo.Profiles);
        Console.WriteLine($"Добавлен пользователь {created.FirstName} {created.LastName}, возраст — {DateTime.Now.Year - created.BirthYear}.");
        OpenProfile(created); return true;
    }
    private static void OpenProfile(Profile profile)
    {
        var items = FileManager.LoadTodos(profile.Id); AppInfo.TodosByProfile[profile.Id] = items;
        var todos = new TodoList(items); Guid owner = profile.Id;
        todos.OnTodoAdded += _ => FileManager.SaveTodos(owner, todos);
        todos.OnTodoDeleted += _ => FileManager.SaveTodos(owner, todos);
        todos.OnTodoUpdated += _ => FileManager.SaveTodos(owner, todos);
        todos.OnStatusChanged += _ => FileManager.SaveTodos(owner, todos);
        todos.OnRestored += () => FileManager.SaveTodos(owner, todos);
        AppInfo.Todos = todos; AppInfo.CurrentProfileId = owner; AppInfo.UndoStack.Clear(); AppInfo.RedoStack.Clear();
        Console.WriteLine($"Вход: {profile.Login}. Введите help для списка команд.");
    }
    private static void Main()
    {
        try
        {
            AppInfo.Profiles = FileManager.LoadProfiles();
            while (!AppInfo.ShouldExit)
            {
                if (AppInfo.CurrentProfileId is null) { LoginOrRegister(); continue; }
                string? input = Prompt("> "); if (input is null) break;
                if (string.IsNullOrWhiteSpace(input)) continue;
                ICommand command = CommandParser.Parse(input); command.Execute();
                if (command.Changed) { AppInfo.UndoStack.Push(command); AppInfo.RedoStack.Clear(); }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or FormatException)
        { Console.Error.WriteLine($"Ошибка работы с данными: {e.Message}"); Environment.ExitCode = 1; }
    }
}
