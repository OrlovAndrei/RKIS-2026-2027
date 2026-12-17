
namespace TodoListApp
{
    public class ExitCommand : ICommand
    {
        public bool ShouldExit { get; private set; }

        public void Execute()
        {
            ShouldExit = true;
        }

        public void Unexecute()
        {
            ShouldExit = false;
        }
    }
}
