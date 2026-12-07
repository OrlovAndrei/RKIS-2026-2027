using System;

namespace TodoAppList.commands;

public class ViewCommand: ICommand
{

    private TodoList taskList;
    private bool showIndex;
    private bool showDone;
    private bool showDate;

    public ViewCommand(bool showIndex,bool showDone,bool showDate, TodoList taskList)
    {
        this.showIndex = showIndex;
        this.showDone = showDone;
        this.showDate = showDate;
        this.taskList = taskList;
    }
    public void Execute()
    {
        taskList.View(showIndex,showDone,showDate);
    }
}
