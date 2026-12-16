namespace TodoListApp
{
    internal class UpdateCommand : ICommand
    {
        public TodoList TodoList { get; }
        public int Index { get; set; }
        public string Text { get; set; } = "";

        public UpdateCommand(TodoList todoList)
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

            item.UpdateText(Text);
            FileManager.SaveTodos(TodoList, FileManager.TodoPath);
        }
    }
}
