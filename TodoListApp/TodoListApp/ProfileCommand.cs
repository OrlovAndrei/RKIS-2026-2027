using System;

// ProfileCommand — команда profile (Лекция 7 «Наследование, интерфейсы»).
class ProfileCommand : ICommand
{
    // Профиль пользователя, с которым работает команда
    public Profile Profile { get; }

    public ProfileCommand(Profile profile)
    {
        Profile = profile;
    }

    public void Execute()
    {
        Console.WriteLine(Profile.GetInfo());
    }
}