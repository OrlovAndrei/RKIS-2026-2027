using System;

namespace TodoListApp
{
    public class ProfileCommand : CommandBase
    {
        public bool Logout { get; set; }

        public override void Execute()
        {
            if (Logout)
            {
                AppInfo.Logout();
                Console.WriteLine("Вы вышли из профиля.");
                return;
            }

            if (AppInfo.CurrentProfile == null)
            {
                Console.WriteLine("Профиль не выбран.");
                return;
            }

            Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
        }
    }
}