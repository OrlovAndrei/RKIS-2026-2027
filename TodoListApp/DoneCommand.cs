namespace TodoListApp
{
    internal class DoneCommand : ICommand
    {
        public TodoList TodoList { get; }
        public int Index { get; set; }

        public DoneCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            TodoItem? item = TodoList[Index];
            if (item == null)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            TodoList.SetStatus(Index, TodoStatus.Completed);
            FileManager.SaveTodos(TodoList, FileManager.TodoPath);
        }
    }
}
