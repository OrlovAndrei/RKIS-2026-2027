using System;

namespace TodoListApp.Commands
{
    public class ProfileCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
        }

        public void Unexecute()
        {
        }
    }
}
