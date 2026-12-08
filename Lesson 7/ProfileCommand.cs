using System;

namespace TodoList
{
    internal class ProfileCommand : ICommand
    {
        public Profile? Profile { get; set; }

        public void Execute()
        {
            if (Profile is null)
            {
                Console.WriteLine("Профиль не задан.");
                return;
            }

            Console.WriteLine(Profile.GetInfo());
        }
    }
}