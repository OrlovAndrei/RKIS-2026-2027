using System;

namespace TodoListApp
{
    public class ViewCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public bool ShowIndex { get; set; }
        public bool ShowStatus { get; set; }
        public bool ShowDate { get; set; }
        public bool ShowAll { get; set; }

        public void Execute()
        {
            if (ShowAll)
            {
                ShowIndex = true;
                ShowStatus = true;
                ShowDate = true;
            }
            TodoList.View(ShowIndex, ShowStatus, ShowDate);
        }
    }

    public class ProfileCommand : ICommand
    {
        public Profile Profile { get; set; }

        public void Execute()
        {
            Console.WriteLine(Profile.GetInfo());
        }
    }

    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("\n--- ДОСТУПНЫЕ КОМАНДЫ ---");
            Console.WriteLine("profile              - показать данные пользователя");
            Console.WriteLine("add <текст>          - добавить задачу");
            Console.WriteLine("add -m / --multiline - добавить многострочную задачу");
            Console.WriteLine("view [флаги]         - показать задачи (флаги: -i, -s, -d, -a)");
            Console.WriteLine("read <индекс>        - показать полную информацию о задаче");
            Console.WriteLine("status <индекс> <статус> - изменить статус (NotStarted, InProgress, Completed, Postponed, Failed)");
            Console.WriteLine("delete <индекс>      - удалить задачу");
            Console.WriteLine("update <индекс> \"текст\" - обновить текст");
            Console.WriteLine("exit                 - выход");
            Console.WriteLine("--------------------------\n");
        }





    }



}