using System;

namespace TodoListApp
{
    public class ProfileCommand : ICommand
    {
        public Profile Profile { get; set; }

        public ProfileCommand(Profile profile)
        {
            Profile = profile;
        }

        public void Execute()
        {
            FileManager.SaveProfile(
                Profile,
                FileManager.ProfileFilePath
            );

            Console.WriteLine(
                $"Профиль: {Profile.GetInfo()}"
            );
        }
    }
}