using System;

class ProfileCommand : ICommand
{
    public bool Logout { get; set; }

    public void Execute()
    {
        if (Logout)
        {
            AppInfo.CurrentProfileId = null;
            AppInfo.Todos = new TodoList();
            AppInfo.ClearHistory();
            Console.WriteLine("Вы вышли из профиля.");
            return;
        }

        if (AppInfo.CurrentProfile == null)
        {
            Console.WriteLine("Пользователь не авторизован.");
            return;
        }

        Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    }

    public void Unexecute()
    {
    }
}
