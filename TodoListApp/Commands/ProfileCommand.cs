using System;

namespace TodoListApp
{
    public class ProfileCommand : ICommand
    {
        public void Execute()
        {
            if (AppInfo.CurrentProfile == null)
            {
                Console.WriteLine("Профиль не задан.");
                return;
            }

            Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
        }

        public void Unexecute()
        {
        }
    }
}
