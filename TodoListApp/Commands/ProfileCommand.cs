using System;

namespace TodoListApp.Commands;

/// <summary>
/// Вывод информации о текущем пользователе.
/// </summary>
public class ProfileCommand : ICommand
{
    public Profile Profile { get; set; } = null!;

    public void Execute()
    {
        FileManager.SaveProfile(Profile, DataPaths.ProfileFilePath);
        Console.WriteLine(Profile.GetInfo());
    }
}