using System;
using TodoListApp;

namespace TodoListApp.Commands;

public class ViewCommand : ICommand
{
    public bool ShowIndex { get; set; }
    public bool ShowDone { get; set; }
    public bool ShowDate { get; set; }
    public TodoList? TodoList { get; set; }

    public void Execute()
    {
        if (TodoList == null)
            throw new InvalidOperationException("TodoList не назначен команде.");

        TodoList.View(ShowIndex, ShowDone, ShowDate);
    }
}