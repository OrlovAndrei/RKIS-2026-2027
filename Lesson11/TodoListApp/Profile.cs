using System;

namespace TodoListApp
{
    public class Profile
    {
        private Guid _id;
        private string _login;
        private string _password;
        private string _firstName;
        private string _lastName;
        private int _birthYear;

        public Guid Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Login
        {
            get { return _login; }
            set { _login = value; }
        }

        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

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

        public Profile(Guid id, string login, string password, string firstName, string lastName, int birthYear)
        {
            _id = id;
            _login = login;
            _password = password;
            _firstName = firstName;
            _lastName = lastName;
            _birthYear = birthYear;
        }

        public Profile(string login, string password, string firstName, string lastName, int birthYear)
            : this(Guid.NewGuid(), login, password, firstName, lastName, birthYear)
        {
        }

        public string GetInfo()
        {
            int age = DateTime.Now.Year - _birthYear;
            return $"{_firstName} {_lastName}, возраст {age}";
        }
    }
}
