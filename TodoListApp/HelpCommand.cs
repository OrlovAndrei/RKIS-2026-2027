using System;

public class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("     help — список команд");
        Console.WriteLine("     profile — данные пользователя");
        Console.WriteLine("     add \"задача\" — добавить задачу");
        Console.WriteLine("     view — показать задачи (флаги: -i, -s, -d, -a)");
        Console.WriteLine("     read < idx > — показать полный текст задачи");
        Console.WriteLine("     exit — выход");
        Console.WriteLine("     done < idx > — отметить задачу выполненной");
        Console.WriteLine("     update < idx > \"new_text\" обновляет текст задачи");
        Console.WriteLine("     delete < idx > — удаление задачи");
        Console.WriteLine("     status < idx > <статус> — изменить статус (InProgress, Completed и т.д.)");
    }
}