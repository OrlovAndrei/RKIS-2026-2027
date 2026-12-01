using System;

namespace TodoListApp
{
    public class ProfileCommand : CommandBase
    {
        public override void Execute()
        {
            if (AppInfo.CurrentProfile == null)
            {
                Console.WriteLine("Профиль не выбран.");
                return;
            }

            Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
        }
    }
}