namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; }
        private TodoItem deletedItem;

        public void Execute()
        {
            if (TodoList != null)
            {
                TodoList.Delete(Index);
            }
        }

        public void Unexecute()
        {
            if (deletedItem != null && TodoList != null)
            {
                TodoList.Insert(Index, _deletedItem);
            }
        }
    }
}