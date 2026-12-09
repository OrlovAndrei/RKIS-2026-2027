using System;

namespace TodoListApp
{
    class DeleteCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; }

        public DeleteCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            TodoList.Delete(Index - 1);
        }
    }
}