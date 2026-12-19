class ProfileCommand : ICommand
{
    private readonly bool logout;

    public ProfileCommand(bool logout = false)
    {
        this.logout = logout;
    }

    public void Execute()
    {
        if (logout) AppInfo.Logout();
        else Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    }

    public void Unexecute() { }
}
