using System;

namespace TodoListApp
{
    internal class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("help — вывести список команд");
            Console.WriteLine("profile — вывести данные пользователя");
            Console.WriteLine("add \"текст задачи\" — добавить задачу");
            Console.WriteLine("add --multiline (или -m) — добавить многострочную задачу, ввод заканчивается строкой !end");
            Console.WriteLine("view — вывести задачи в виде таблицы, флаги:");
            Console.WriteLine("    --index, -i — показать индекс");
            Console.WriteLine("    --status, -s — показать статус");
            Console.WriteLine("    --update-date, -d — показать дату последнего изменения");
            Console.WriteLine("    --all, -a — показать все данные");
            Console.WriteLine("read <idx> — вывести полный текст задачи, статус и дату изменения");
            Console.WriteLine("status <idx> <статус> — изменить статус задачи: notstarted, inprogress, completed, postponed, failed");
            Console.WriteLine("delete <idx> — удалить задачу");
            Console.WriteLine("update <idx> \"новый текст\" — изменить текст задачи");
            Console.WriteLine("exit — завершить программу");
        }
    }
}
