namespace TodoListApp
{
    public class ViewCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public bool ShowIndex { get; set; }
        public bool ShowStatus { get; set; }
        public bool ShowDate { get; set; }

        public ViewCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            TodoList.View(ShowIndex, ShowStatus, ShowDate);
        }
    }
}
