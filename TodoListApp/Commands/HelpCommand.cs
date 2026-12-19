class HelpCommand : ICommand
{
    public void Execute() => Help();
    public void Unexecute() { }
    private static void Help()
    {
        Console.WriteLine("help — список команд");
        Console.WriteLine("profile — показать профиль; profile --out или -o — выйти из профиля");
        Console.WriteLine("add \"текст\" — добавить задачу; add --multiline или -m — ввод до !end");
        Console.WriteLine("view — показать задачи; -i, -s, -d, -a или --index, --status, --update-date, --all");
        Console.WriteLine("status <индекс> <статус> — изменить статус");
        Console.WriteLine("read <индекс> — полная информация");
        Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("undo — отменить команду");
        Console.WriteLine("redo — повторить команду");
        Console.WriteLine("exit — выход");
    }
}
