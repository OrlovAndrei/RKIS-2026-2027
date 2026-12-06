using System;
using System.IO;

class Program
{
    static void Main()
    {
        PrintHeader();

        string dataDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        AppInfo.ProfileFilePath = Path.Combine(dataDirPath, "profile.txt");
        AppInfo.TodoFilePath = Path.Combine(dataDirPath, "todo.csv");

        FileManager.EnsureDataDirectory(dataDirPath);

        if (File.Exists(AppInfo.ProfileFilePath))
        {
            AppInfo.CurrentProfile = FileManager.LoadProfile(AppInfo.ProfileFilePath);
        }
        else
        {
            File.WriteAllText(AppInfo.ProfileFilePath, "");
        }

        if (AppInfo.CurrentProfile == null)
        {
            RegisterUser();
            FileManager.SaveProfile(AppInfo.CurrentProfile, AppInfo.ProfileFilePath);
        }
        else
        {
            Console.WriteLine($"С возвращением, {AppInfo.CurrentProfile.GetInfo()}!");
        }

        if (File.Exists(AppInfo.TodoFilePath))
        {
            AppInfo.Todos = FileManager.LoadTodos(AppInfo.TodoFilePath);
        }
        else
        {
            AppInfo.Todos = new TodoList();
            File.WriteAllText(AppInfo.TodoFilePath, "");
        }

        Console.WriteLine("\nВведите команду (для справки введите help):");

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (input == null)
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            ICommand command = CommandParser.Parse(input);
            command.Execute();

            if (IsUndoableSucceeded(command))
            {
                AppInfo.UndoStack.Push(command);
                AppInfo.RedoStack.Clear();
            }
        }
    }

    static bool IsUndoableSucceeded(ICommand command)
    {
        if (command is AddCommand addCommand)
        {
            return addCommand.Succeeded;
        }
        if (command is DeleteCommand deleteCommand)
        {
            return deleteCommand.Succeeded;
        }
        if (command is UpdateCommand updateCommand)
        {
            return updateCommand.Succeeded;
        }
        if (command is StatusCommand statusCommand)
        {
            return statusCommand.Succeeded;
        }
        return false;
    }

    static void PrintHeader()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("Работу выполнили: Чичикин и Мартемьянов");
        Console.WriteLine("Группа: 3831");
        Console.WriteLine("========================================\n");
    }

    static void RegisterUser()
    {
        Console.Write("Введите имя: ");
        string firstName = Console.ReadLine() ?? "";
        Console.Write("Введите фамилию: ");
        string lastName = Console.ReadLine() ?? "";

        int birthYear;
        while (true)
        {
            Console.Write("Введите год рождения: ");
            string? yearInput = Console.ReadLine();
            if (int.TryParse(yearInput, out birthYear) && birthYear > 1900 && birthYear <= DateTime.Now.Year)
            {
                break;
            }
            Console.WriteLine("Некорректный год рождения, попробуйте снова.");
        }

        AppInfo.CurrentProfile = new Profile(firstName, lastName, birthYear);
        Console.WriteLine($"\nДобавлен пользователь {AppInfo.CurrentProfile.GetInfo()}");
    }
}
