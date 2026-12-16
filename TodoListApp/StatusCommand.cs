namespace TodoListApp
{
    internal class StatusCommand : ICommand
    {
        public TodoList TodoList { get; }
        public int Index { get; set; }
        public TodoStatus Status { get; set; }

        public StatusCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            if (TodoList[Index] == null)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            TodoList.SetStatus(Index, Status);
            FileManager.SaveTodos(TodoList, FileManager.TodoPath);
        }
    }
}
