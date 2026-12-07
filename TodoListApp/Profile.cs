using System;

namespace TodoListApp
{
    internal class Profile
    {
        public string FirstName { get; }
        public string LastName { get; }
        public int BirthYear { get; }

        public Profile(string firstName, string lastName, int birthYear)
        {
            FirstName = firstName;
            LastName = lastName;
            BirthYear = birthYear;
        }

        // Возвращает строку вида "Имя Фамилия, возраст N"
        public string GetInfo()
        {
            int age = DateTime.Now.Year - BirthYear;
            return $"{FirstName} {LastName}, возраст {age}";
        }
    }
}
