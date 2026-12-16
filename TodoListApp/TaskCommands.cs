public abstract class TaskCommand : ICommand
{
    public required TodoList List { get; init; }
    public int Index { get; init; }

    public abstract void Execute();
}

public class ReadCommand : TaskCommand
{
    public override void Execute()
    {
        Console.WriteLine(List.GetItem(Index)!.GetFullInfo());
    }
}

public class UpdateCommand : TaskCommand
{
    public required string Text { get; init; }

    public override void Execute()
    {
        List.GetItem(Index)!.UpdateText(Text);
        List.Save();
        Console.WriteLine("Текст изменён");
    }
}

public class DeleteCommand : TaskCommand
{
    public override void Execute()
    {
        List.Delete(Index);
        Console.WriteLine("Задача удалена");
    }
}

public class DoneCommand : TaskCommand
{
    public override void Execute()
    {
        List.GetItem(Index)!.MarkDone();
        List.Save();
        Console.WriteLine("Задача выполнена");
    }
}
