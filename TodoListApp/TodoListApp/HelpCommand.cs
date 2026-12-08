using System;

// HelpCommand — команда help (Лекция 7 «Наследование, интерфейсы»).
// Реализует интерфейс ICommand и печатает список команд.
// Списком задач и профилем не пользуется
class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("  help    — список команд");
        Console.WriteLine("  profile — данные пользователя");
        Console.WriteLine("  view [флаги] — показать задачи (-i индекс, -s статус, -d дата, -a всё)");
        Console.WriteLine("  add \"текст задачи\" — добавить задачу");
        Console.WriteLine("  add --multiline (или add -m) — многострочная задача, ввод до строки !end");
        Console.WriteLine("  done <номер> — отметить задачу выполненной");
        Console.WriteLine("  update <номер> \"новый текст\" — изменить текст задачи");
        Console.WriteLine("  delete <номер> — удалить задачу");
        Console.WriteLine("  read <номер> — показать задачу целиком (текст, статус, дата)");
        Console.WriteLine("  exit    — выход из программы");
    }
}