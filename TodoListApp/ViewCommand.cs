namespace TodoListApp
{
    public class ViewCommand : CommandBase
    {
        public bool ShowIndex { get; set; }
        public bool ShowStatus { get; set; }
        public bool ShowDate { get; set; }

        public override void Execute()
        {
            AppInfo.Todos.View(ShowIndex, ShowStatus, ShowDate);
        }
    }
}