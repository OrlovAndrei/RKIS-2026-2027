using TodoListApp;

namespace TodoListApp.Commands;

public sealed class ProfileCommand : ICommand
{
    private readonly Profile _profile;

    public ProfileCommand(Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        _profile = profile;
    }

    public void Execute() => Console.WriteLine(_profile.GetInfo());
}
