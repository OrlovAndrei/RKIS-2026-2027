using System;

public class MessageCommand : ICommand
{
    public string Message { get; set; } = string.Empty;

    public void Execute()
    {
        if (!string.IsNullOrEmpty(Message))
        {
            Console.WriteLine(Message);
        }
    }
}