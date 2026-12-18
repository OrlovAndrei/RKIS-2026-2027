using System;

namespace TodoListApp.Commands
{
    public class ExitCommand : ICommand
    {
        public void Execute()
        {
            Environment.Exit(0);
        }

        public void Unexecute()
        {
        }
    }
}
