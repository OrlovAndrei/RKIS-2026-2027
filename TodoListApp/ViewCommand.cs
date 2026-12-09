namespace TodoListApp
{
    class ViewCommand : ICommand
    {
        public bool ShowIndex { get; set; }
        public bool ShowDone { get; set; }
        public bool ShowDone { get; set; }

        public TodoList TodoList { get; set; }

        public ViewCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            TodoList.View(ShowIndex, ShowDone, ShowDate);
        }
    }
}    