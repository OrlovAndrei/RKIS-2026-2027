namespace TodoList;
internal sealed class ExitCommand : ICommand { public void Execute() => AppInfo.ShouldExit = true; }
