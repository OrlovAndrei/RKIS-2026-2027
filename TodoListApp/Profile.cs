
using System;

namespace TodoListApp
{
    public class Profile
    {
        public Guid Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int BirthYear { get; set; }

        public Profile(
            string firstName,
            string lastName,
            int birthYear,
            string login = "",
            string password = "")
        {
            Id = Guid.NewGuid();
            FirstName = firstName;
            LastName = lastName;
            BirthYear = birthYear;
            Login = login;
            Password = password;
        }

        public string GetInfo()
        {
            int age = DateTime.Now.Year - BirthYear;
            return $"{FirstName} {LastName}, возраст {age}";
        }
    }
}

