using System;

class ProfileCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.CurrentProfile == null)
        {
            Console.WriteLine("Пользователь не зарегистрирован.");
            return;
        }

        Console.WriteLine(AppInfo.CurrentProfile.GetInfo());

        if (!string.IsNullOrEmpty(AppInfo.ProfileFilePath))
        {
            FileManager.SaveProfile(AppInfo.CurrentProfile, AppInfo.ProfileFilePath);
        }
    }

    public void Unexecute()
    {
    }
}
