using System;

namespace TodoListApp
{
    public class ProfileCommand : ICommand
    {
        public bool Logout { get; set; }

        public void Execute()
        {
            if (Logout)
            {
                AppInfo.CurrentProfileId = null;
                AppInfo.Todos = null;
                AppInfo.ClearHistory();
                Console.WriteLine("Вы вышли из текущего профиля.");
                return;
            }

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
