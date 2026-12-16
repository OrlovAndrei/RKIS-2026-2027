public class StatusCommand : TaskCommand
{
    public TodoStatus Status { get; init; }

    public override void Execute()
    {
        List.SetStatus(Index, Status);
        Console.WriteLine($"Задача №{Index + 1} — {List[Index].StatusText}");
    }
}
