using System;

namespace TodoListApp
{
    public class ProfileCommand : ICommand
    {
        public Profile Profile { get; set; }
        public string FilePath { get; set; } = "";

        public ProfileCommand(Profile profile)
        {
            Profile = profile;
        }

        public void Execute()
        {
            Console.WriteLine(Profile.GetInfo());
            if (!string.IsNullOrEmpty(FilePath))
            {
                FileManager.SaveProfile(Profile, FilePath);
            }
        }
    }
}
