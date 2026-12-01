using System;

namespace TodoListApp.Commands;

/// <summary>
/// Вывод списка доступных команд.
/// </summary>
public class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("  help     — показать список команд;");
        Console.WriteLine("  profile  — показать данные пользователя;");
        Console.WriteLine("  add      — добавить задачу (add \"текст задачи\");");
        Console.WriteLine("             add --multiline | -m — многострочный ввод до !end;");
        Console.WriteLine("  view     — показать задачи; флаги: --index/-i, --status/-s,");
        Console.WriteLine("             --update-date/-d, --all/-a (можно комбинировать, например -is);");
        Console.WriteLine("  read     — показать полный текст задачи (read <индекс>);");
        Console.WriteLine("  done     — отметить задачу выполненной (done <индекс>);");
        Console.WriteLine("  delete   — удалить задачу (delete <индекс>);");
        Console.WriteLine("  update   — изменить текст задачи (update <индекс> \"новый текст\");");
        Console.WriteLine("  exit     — завершить работу программы.");
    }
}