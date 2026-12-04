
namespace TodoListApp
{
    public class ViewCommand : ICommand
    {
        private TodoList _todoList;
        private bool _showIndex;
        private bool _showStatus;
        private bool _showDate;

        public ViewCommand(
            TodoList todoList,
            bool showIndex,
            bool showStatus,
            bool showDate)
        {
            _todoList = todoList;
            _showIndex = showIndex;
            _showStatus = showStatus;
            _showDate = showDate;
        }

        public void Execute()
        {
            _todoList.View(
                _showIndex,
                _showStatus,
                _showDate
            );
        }
    }
}
