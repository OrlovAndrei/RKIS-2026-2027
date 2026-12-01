using System.Collections.Generic;

namespace TodoListApp
{
    /// <summary>
    /// Общее состояние приложения: текущий профиль, список задач и история команд.
    /// </summary>
    public static class AppInfo
    {
        public static TodoList Todos { get; set; }
        public static Profile CurrentProfile { get; set; }

        public static Stack<ICommand> UndoStack { get; } = new Stack<ICommand>();
        public static Stack<ICommand> RedoStack { get; } = new Stack<ICommand>();

        /// <summary>Выполняет команду и запоминает её в истории, если она изменяет данные.</summary>
        public static void ExecuteCommand(ICommand command)
        {
            if (command == null)
            {
                return;
            }

            command.Execute();

            if (command is CommandBase baseCommand && baseCommand.CanUndo && baseCommand.HasEffect)
            {
                UndoStack.Push(command);
                RedoStack.Clear();
            }
        }

        public static void SaveTodos()
        {
            if (Todos != null)
            {
                FileManager.SaveTodos(Todos, FileManager.TodoFilePath);
            }
        }

        public static void ResetHistory()
        {
            UndoStack.Clear();
            RedoStack.Clear();
        }
    }
}