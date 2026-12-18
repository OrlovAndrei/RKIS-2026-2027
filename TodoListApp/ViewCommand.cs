using System;

namespace TodoListApp
{
    public class ViewCommand : ICommand
    {
        public bool ShowIndex { get; set; }
        public bool ShowStatus { get; set; }
        public bool ShowDate { get; set; }
        public TodoList TodoList { get; set; }

        public void Execute()
        {
            Console.WriteLine("Ваши задачи:");

            if (ShowIndex)  Console.Write($"{"Idx",-4} | ");
            Console.Write($"{"Задача",-32} | ");
            if (ShowStatus) Console.Write($"{"Статус",-12} | ");
            if (ShowDate)   Console.Write($"{"Дата",-10} | ");
            Console.WriteLine();
            Console.WriteLine(new string('-', 75));

            if (TodoList.Count == 0)
            {
                Console.WriteLine("  (Список пуст)");
                return;
            }

            int i = 0;
            foreach (TodoItem item in TodoList)
            {
                string shortText = item.Text.Replace("\r", " ").Replace("\n", " ");
                if (shortText.Length > 30) shortText = shortText.Substring(0, 27) + "...";

                if (ShowIndex)  Console.Write($"{i,-4} | ");
                Console.Write($"{shortText,-32} | ");
                if (ShowStatus) Console.Write($"{item.Status,-12} | ");
                if (ShowDate)   Console.Write($"{item.LastUpdate.ToString("dd.MM.yyyy"),-10} | ");
                Console.WriteLine();
                i++;
            }
        }

        public void Unexecute() { }
    }
}