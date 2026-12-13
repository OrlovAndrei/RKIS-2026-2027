namespace TodoListApp
{
    public class ViewCommand : ICommand
    {
        private readonly TodoList _todoList;
        private readonly bool _isTable;

        public ViewCommand(TodoList todoList, bool isTable)
        {
            _todoList = todoList;
            _isTable = isTable;
        }

        public void Execute()
        {
            if (_isTable)
            {
                _todoList.View(true, true, true);
            }
            else
            {
                _todoList.View(false, false, false);
            }
        }
    }
}