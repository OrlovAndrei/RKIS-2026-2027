namespace TodoList
{
    internal class ExitCommand : ICommand
    {
        public bool ShouldExit { get; private set; }

        public void Execute()
        {
            ShouldExit = true;
        }
    }
}