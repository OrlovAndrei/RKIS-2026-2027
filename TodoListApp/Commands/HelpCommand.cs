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
        Console.WriteLine("             profile --out | -o — выйти из текущего профиля;");
        Console.WriteLine("  add      — добавить задачу (add \"текст задачи\");");
        Console.WriteLine("             add --multiline | -m — многострочный ввод до !end;");
        Console.WriteLine("  view     — показать задачи; флаги: --index/-i, --status/-s,");
        Console.WriteLine("             --update-date/-d, --all/-a (можно комбинировать, например -is);");
        Console.WriteLine("  read     — показать полный текст задачи (read <индекс>);");
        Console.WriteLine("  status   — изменить статус задачи (status <индекс> <статус>);");
        Console.WriteLine("             статусы: notstarted, inprogress, completed, postponed, failed;");
        Console.WriteLine("  delete   — удалить задачу (delete <индекс>);");
        Console.WriteLine("  update   — изменить текст задачи (update <индекс> \"новый текст\");");
        Console.WriteLine("  undo     — отменить последнее действие;");
        Console.WriteLine("  redo     — повторить отменённое действие;");
        Console.WriteLine("  exit     — завершить работу программы.");
    }

    public void Unexecute()
    {
        // Вывод справки не изменяет данные.
    }
}