using System;

namespace TodoListApp
{
    public class Profile
    {
        private string _firstName;
        private string _lastName;
        private int _birthYear;

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public int BirthYear
        {
            get { return _birthYear; }
            set { _birthYear = value; }
        }

        public Profile(string firstName, string lastName, int birthYear)
        {
            _firstName = firstName;
            _lastName = lastName;
            _birthYear = birthYear;
        }

        public string GetInfo()
        {
            int age = DateTime.Now.Year - _birthYear;
            return $"{_firstName} {_lastName}, возраст {age}";
        }
    }
}
