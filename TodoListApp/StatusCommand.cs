using System;

namespace TodoList
{
    public class StatusCommand : ICommand
    {
        private TodoList _todos;
        private string _filePath;
        private int _index;
        private TodoStatus _newStatus;

        public StatusCommand(TodoList todos, string filePath, int index, TodoStatus newStatus)
        {
            _todos = todos;
            _filePath = filePath;
            _index = index;
            _newStatus = newStatus;
        }

        public void Execute()
        {
            try
            {
                _todos.SetStatus(_index - 1, _newStatus);
                FileManager.SaveTodos(_todos, _filePath);
                Console.WriteLine($"[Успех] Статус задачи {_index} изменен на {_newStatus}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка] {ex.Message}");
            }
        }
    }
}