using System;

class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Список команд:");
        Console.WriteLine("  help - показать список доступных команд");
        Console.WriteLine("  profile - вывести данные пользователя");
        Console.WriteLine("  profile --out (-o) - выйти из текущего профиля");
        Console.WriteLine("  add \"текст\" - добавить новую задачу");
        Console.WriteLine("  add --multiline (-m) - добавить многострочную задачу, ввод завершается строкой !end");
        Console.WriteLine("  view [флаги] - показать задачи в виде таблицы");
        Console.WriteLine("      --index (-i) - показывать номер задачи");
        Console.WriteLine("      --status (-s) - показывать статус задачи");
        Console.WriteLine("      --update-date (-d) - показывать дату изменения");
        Console.WriteLine("      --all (-a) - показывать все данные");
        Console.WriteLine("      короткие флаги можно объединять, например: view -is");
        Console.WriteLine("  status <номер> <статус> - изменить статус задачи (notstarted, inprogress, completed, postponed, failed)");
        Console.WriteLine("  delete <номер> - удалить задачу");
        Console.WriteLine("  update <номер> \"текст\" - изменить задачу");
        Console.WriteLine("  read <номер> - показать полный текст задачи, статус и дату изменения");
        Console.WriteLine("  undo - отменить последнюю команду");
        Console.WriteLine("  redo - вернуть отменённую команду");
        Console.WriteLine("  exit - завершить работу программы");
    }

    public void Unexecute()
    {
    }
}
