using System;

namespace TodoAppList.commands;

public class ViewCommand: ICommand
{

    private TodoList taskList;
    private bool showIndex;
    private bool showStatus;
    private bool showDate;

    public ViewCommand(bool showIndex,bool showStatus,bool showDate, TodoList taskList)
    {
        this.showIndex = showIndex;
        this.showStatus = showStatus;
        this.showDate = showDate;
        this.taskList = taskList;
    }
    public void Execute()
    {
        taskList.View(showIndex,showStatus,showDate);
    }
}
