
using System;

namespace TodoListApp
{
    public class ProfileCommand : ICommand
    {
        private readonly string _arg;

        public ProfileCommand(string arg = "")
        {
            _arg = arg ?? "";
        }

        public void Execute()
        {
            string arg = _arg.Trim();

            if (arg.Equals("--out", StringComparison.OrdinalIgnoreCase) ||
                arg.Equals("-o", StringComparison.OrdinalIgnoreCase))
            {
                FileManager.SaveTodos(
                    AppInfo.Todos,
                    FileManager.GetTodosFilePath(AppInfo.CurrentProfileId)
                );

                AppInfo.UndoStack.Clear();
                AppInfo.RedoStack.Clear();
                AppInfo.ShouldLogout = true;

                Console.WriteLine("Выход из профиля.");
                return;
            }

            if (arg.Equals("edit", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("Введите новое имя: ");
                string firstName = Console.ReadLine() ?? "";

                Console.Write("Введите новую фамилию: ");
                string lastName = Console.ReadLine() ?? "";

                Console.Write("Введите новый год рождения: ");

                int birthYear = int.TryParse(
                    Console.ReadLine(),
                    out int year
                ) ? year : AppInfo.CurrentProfile.BirthYear;

                AppInfo.CurrentProfile.FirstName = firstName;
                AppInfo.CurrentProfile.LastName = lastName;
                AppInfo.CurrentProfile.BirthYear = birthYear;

                FileManager.SaveProfiles(
                    AppInfo.Profiles,
                    FileManager.ProfileFilePath
                );

                Console.WriteLine("Профиль обновлён и сохранён.");
            }

            Console.WriteLine(
                "\nПрофиль: " + AppInfo.CurrentProfile.GetInfo()
            );
        }

        public void Unexecute()
        {
        }
    }
}
