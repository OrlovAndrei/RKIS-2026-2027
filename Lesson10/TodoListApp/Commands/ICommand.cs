namespace TodoListApp.Commands
{
    public interface ICommand
    {
        void Execute();
        void Unexecute();
    }
}
