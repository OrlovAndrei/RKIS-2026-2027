
using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        private TodoList _todoList;
        private int _index;
        private TodoStatus _status;

        public StatusCommand(TodoList todoList, int index, TodoStatus status)
        {
            _todoList = todoList;
            _index = index;
            _status = status;
        }

        public void Execute()
        {
            TodoItem item = _todoList.GetItem(_index);

            if (item == null)
            {
                Console.WriteLine("Ошибка: задача с таким номером не найдена.");
                return;
            }

            _todoList.SetStatus(_index, _status);

            FileManager.SaveTodos(
                _todoList,
                FileManager.TodoFilePath
            );

            Console.WriteLine(
                $"Статус задачи [{_index + 1}] изменён на: {_status}"
            );
        }
    }
}
