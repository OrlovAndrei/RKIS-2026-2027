namespace TodoListApp
{
    internal class DeleteCommand : ICommand
    {
        public TodoList TodoList { get; }
        public int Index { get; set; }

        public DeleteCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            TodoItem? item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            TodoList.Delete(Index);
            FileManager.SaveTodos(TodoList, FileManager.TodoPath);
        }
    }
}
