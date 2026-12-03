
namespace TodoListApp
{
    public class ViewCommand : ICommand
    {
        public TodoList TodoList { get; set; }

        public bool ShowIndex { get; set; }
        public bool ShowStatus { get; set; }
        public bool ShowDate { get; set; }

        public ViewCommand(
            TodoList todoList,
            bool showIndex,
            bool showStatus,
            bool showDate)
        {
            TodoList = todoList;
            ShowIndex = showIndex;
            ShowStatus = showStatus;
            ShowDate = showDate;
        }

        public void Execute()
        {
            TodoList.View(
                ShowIndex,
                ShowStatus,
                ShowDate
            );
        }
    }
}