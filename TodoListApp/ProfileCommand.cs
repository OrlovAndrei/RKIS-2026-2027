namespace TodoListApp
{
    internal class ProfileCommand : ICommand
    {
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
}
