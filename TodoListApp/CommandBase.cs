namespace TodoListApp
{
    /// <summary>
    /// Базовая реализация команды. Наследники переопределяют Execute,
    /// а команды, изменяющие данные, — ещё CanUndo и Unexecute.
    /// </summary>
    public abstract class CommandBase : ICommand
    {
        /// <summary>true, если действие команды можно отменить через undo.</summary>
        public virtual bool CanUndo => false;

        /// <summary>true, если последний Execute действительно изменил данные.</summary>
        public bool HasEffect { get; protected set; }

        public abstract void Execute();

        public virtual void Unexecute()
        {
        }
    }
}