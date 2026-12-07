using System;

public class ExitCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Завершение программы...");
        Environment.Exit(0);
    }
}