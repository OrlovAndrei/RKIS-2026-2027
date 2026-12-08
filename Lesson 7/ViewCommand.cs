namespace TodoList
{
    internal class ViewCommand : ICommand
    {
        public TodoList? TodoList { get; set; }
        public bool ShowIndex { get; set; }
        public bool ShowStatus { get; set; }
        public bool ShowDate { get; set; }

        public void Execute()
        {
            if (TodoList is null)
            {
                return;
            }

            bool includeIndex = ShowIndex;
            bool includeStatus = ShowStatus;
            bool includeDate = ShowDate;

            TodoList.View(includeIndex, includeStatus, includeDate);
        }
    }
}