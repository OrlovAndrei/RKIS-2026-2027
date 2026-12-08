using System;

namespace TodoList
{
    internal class Profile
    {
        private string _firstName;
        private string _lastName;
        private int _birthYear;

        public string FirstName
        {
            get => _firstName;
            set => _firstName = value ?? string.Empty;
        }

        public string LastName
        {
            get => _lastName;
            set => _lastName = value ?? string.Empty;
        }

        public int BirthYear
        {
            get => _birthYear;
            set => _birthYear = value;
        }

        public Profile(string firstName, string lastName, int birthYear)
        {
            _firstName = firstName ?? string.Empty;
            _lastName = lastName ?? string.Empty;
            _birthYear = birthYear;
        }

        public string GetInfo()
        {
            int age = DateTime.Now.Year - _birthYear;
            if (age < 0)
            {
                age = 0;
            }

            return $"{_firstName} {_lastName}, возраст {age}";
        }
    }
}