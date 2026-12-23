namespace TodoListApp.Commands
{
    /// <summary>
    /// Интерфейс команды для консольного приложения TodoList.
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Выполняет действие команды.
        /// </summary>
        void Execute();
    }
}