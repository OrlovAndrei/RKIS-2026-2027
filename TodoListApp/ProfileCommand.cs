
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
            if (_arg.Trim().Equals("edit", StringComparison.OrdinalIgnoreCase))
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

                FileManager.SaveProfile(
                    AppInfo.CurrentProfile,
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
            // Изменение профиля не участвует в отмене команд.
        }
    }
}
