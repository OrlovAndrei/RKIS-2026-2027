namespace TodoListApp
{
    internal class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - данные пользователя");
            Console.WriteLine("add \"текст задачи\" - добавить задачу");
            Console.WriteLine("add --multiline (-m) - вводить строки до !end");
            Console.WriteLine("view - показать тексты задач. Флаги можно объединять, например view -is");
            Console.WriteLine("  --index (-i) - индекс, --status (-s) - статус");
            Console.WriteLine("  --update-date (-d) - дата изменения, --all (-a) - все поля");
            Console.WriteLine("Индексы начинаются с 0.");
            Console.WriteLine("done <idx> - отметить выполнение");
            Console.WriteLine("status <idx> <статус> - изменить статус, например status 0 inprogress");
            Console.WriteLine("  notstarted, inprogress, completed, postponed, failed");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"текст\" - изменить задачу");
            Console.WriteLine("read <idx> - показать задачу полностью");
            Console.WriteLine("exit - выйти");
        }
    }
}
