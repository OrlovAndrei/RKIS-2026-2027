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
        public string BirthYear { get; set; }


        public Profile(string login, string password, string firstName, string lastName, string birthYear)
        {
            Id = Guid.NewGuid();
            Login = login;
            Password = password;
            FirstName = firstName;
            LastName = lastName;
            BirthYear = birthYear;
        }

        public Profile(Guid id, string login, string password, string firstName, string lastName, string birthYear)
        {
            Id = id;
            Login = login;
            Password = password;
            FirstName = firstName;
            LastName = lastName;
            BirthYear = birthYear;
        }

        public string GetInfo()
        {
            if (int.TryParse(BirthYear, out int year))
            {
                int age = DateTime.Now.Year - year;
                return $"{FirstName} {LastName}, возраст {age}";
            }
            return $"{FirstName} {LastName}, {BirthYear}";
        }
    }
}