using System;

namespace TodoListApp.Commands
{
    public class ProfileCommand : ICommand
    {
        public bool IsLogout { get; set; }

        public void Execute()
        {
            if (IsLogout)
            {
                AppInfo.CurrentProfileId = null;
                AppInfo.UndoStack.Clear();
                AppInfo.RedoStack.Clear();
                Console.WriteLine("Выход из профиля выполнен");
                return;
            }
            if (AppInfo.CurrentProfile != null)
            {
                Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
            }
        }

        public void Unexecute()
        {
        }
    }
}
