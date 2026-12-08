using System;

namespace TodoAppList.commands;

public class ExitCommand: ICommand
{
    public void Execute()
    {
        Console.WriteLine("Closing program...");
    }
}
