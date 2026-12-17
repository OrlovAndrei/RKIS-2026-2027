using System;

namespace TodoListApp
{
    public class ProfileCommand : ICommand
    {
        public Profile Profile { get; set; }
        public bool IsLogout { get; set; }

        public void Execute()
        {
            if (IsLogout)
            {
                Console.WriteLine("Выход из профиля...");
                return;
            }

            if (Profile != null)
            {
                Console.WriteLine(Profile.GetInfo());
            }
        }

        public void Unexecute() { }
    }
}