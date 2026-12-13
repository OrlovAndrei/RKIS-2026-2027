using System;

class ViewCommand : ICommand
{
    public bool ShowIndex { get; set; }
    public bool ShowStatus { get; set; }
    public bool ShowDate { get; set; }

    public void Execute()
    {
        if (AppInfo.CurrentProfileId == null)
        {
            return;
        }

        AppInfo.Todos.View(ShowIndex, ShowStatus, ShowDate);
    }

    public void Unexecute()
    {
    }
}
