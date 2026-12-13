using System;

namespace TodoListApp
{
    public class ProfileCommand : ICommand
    {
        private readonly Profile _profile;
        private readonly string _arg;

        public ProfileCommand(Profile profile, string arg = "")
        {
            _profile = profile;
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
                int birthYear = int.TryParse(Console.ReadLine(), out int year) ? year : _profile.BirthYear;

                _profile.FirstName = firstName;
                _profile.LastName = lastName;
                _profile.BirthYear = birthYear;

                FileManager.SaveProfile(_profile, FileManager.ProfileFilePath);
                Console.WriteLine("Профиль обновлён и сохранён.");
            }

            Console.WriteLine("\nПрофиль: " + _profile.GetInfo());
        }
    }
}