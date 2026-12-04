using System;

namespace TodoListApp
{
    public class Profile
    {
        public Guid Id { get; }
        public string Login { get; }
        public string Password { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public int BirthYear { get; }

        public Profile(string login, string password, string firstName, string lastName, int birthYear)
            : this(Guid.NewGuid(), login, password, firstName, lastName, birthYear)
        {
        }

        public Profile(Guid id, string login, string password, string firstName, string lastName, int birthYear)
        {
            Id = id;
            Login = login ?? string.Empty;
            Password = password ?? string.Empty;
            FirstName = firstName ?? string.Empty;
            LastName = lastName ?? string.Empty;
            BirthYear = birthYear;
        }

        public string GetInfo()
        {
            int age = DateTime.Now.Year - BirthYear;
            return $"{FirstName} {LastName}, возраст {age} (логин: {Login})";
        }
    }
}
