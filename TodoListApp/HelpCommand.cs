using System;

namespace TodoListApp
{
    public class HelpCommand : CommandBase
    {
        public override void Execute()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help     - показать список команд");
            Console.WriteLine("  profile  - показать данные пользователя");
            Console.WriteLine("  profile --out | -o - выйти из текущего профиля");
            Console.WriteLine("  add \"текст задачи\" - добавить новую задачу");
            Console.WriteLine("  add --multiline | -m - добавить многострочную задачу (ввод до !end)");
            Console.WriteLine("  view [--index|-i] [--status|-s] [--update-date|-d] [--all|-a] - показать задачи");
            Console.WriteLine("  read <индекс> - показать полный текст задачи, статус и дату");
            Console.WriteLine("  status <индекс> <статус> - изменить статус задачи");
            Console.WriteLine("      статусы: notstarted, inprogress, completed, postponed, failed");
            Console.WriteLine("  delete <индекс> - удалить задачу");
            Console.WriteLine("  update <индекс> \"новый текст\" - изменить текст задачи");
            Console.WriteLine("  undo     - отменить последнее действие");
            Console.WriteLine("  redo     - повторить отменённое действие");
            Console.WriteLine("  exit     - завершить программу");
        }
    }
}