namespace TodoListApp
{
    internal class ReadCommand : ICommand
    {
        public TodoList TodoList { get; }
        public int Index { get; set; }

        public ReadCommand(TodoList todoList)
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

            Console.WriteLine(item.GetFullInfo());
        }
    }
}
