namespace TodoListApp
{
    public interface ICommand
    {
        void Execute();

        /// <summary>Отменяет действие команды. Для команд без побочных эффектов ничего не делает.</summary>
        void Unexecute();
    }
}