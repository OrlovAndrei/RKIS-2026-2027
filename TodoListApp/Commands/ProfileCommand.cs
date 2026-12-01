using System;

namespace TodoListApp.Commands;

/// <summary>
/// Вывод информации о текущем пользователе.
/// </summary>
public class ProfileCommand : ICommand
{
    public void Execute()
    {
        FileManager.SaveProfiles(AppInfo.Profiles, DataPaths.ProfileFilePath);
        Console.WriteLine(AppInfo.CurrentProfile!.GetInfo());
    }

    public void Unexecute()
    {
        // Просмотр профиля не изменяет данные.
    }
}