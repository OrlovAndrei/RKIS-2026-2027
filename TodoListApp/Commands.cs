using System;

namespace TodoList
{
    // 1. Команда добавления
    public class AddCommand : ICommand
    {
        public string Text { get; set; } = "";
        public bool Multiline { get; set; } = false;
        public TodoList TodoList { get; set; } = null!;
        public string FilePath { get; set; } = "";

        public void Execute()
        {
            if (Multiline)
            {
                Console.WriteLine("Введите текст (для завершения введите !end с новой строки):");
                string fullText = "";
                while (true)
                {
                    string? line = Console.ReadLine();
                    if (line == null || line == "!end") 
                      break; 
                    fullText += line + "\n";
                }
                Text = fullText.Trim();
            }

            if (!string.IsNullOrEmpty(Text))
            {
                TodoList.Add(new TodoItem(Text));
                FileManager.SaveTodos(TodoList, FilePath);
                Console.WriteLine("Задача добавлена.");
            }
            else
            {
                Console.WriteLine("Ошибка: текст задачи пуст.");
            }
        }
    }

    // 2. Команда просмотра
    public class ViewCommand : ICommand
    {
        public TodoList TodoList { get; set; } = null!;
        
        public bool ShowIndex { get; set; } = false;
        public bool ShowDone { get; set; } = false;
        public bool ShowDate { get; set; } = false;

        public void Execute()
        {
            if (TodoList.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            int i = 1;
            // Перебираем задачи с помощью нашего нового итератора yield return
            foreach (var task in TodoList)
            {
                string prefix = ShowIndex ? $"{i}. " : "";
                Console.WriteLine(prefix + task.GetShortInfo());
                i++;
            }
        }
    }

    // 3. Команда обновления текста
    public class UpdateCommand : ICommand
    {
        public int Index { get; set; }
        public string Text { get; set; } = "";
        public TodoList TodoList { get; set; } = null!;
        public string FilePath { get; set; } = "";

        public void Execute()
        {
            // Используем индексатор [] вместо старого GetItem
            if (Index >= 0 && Index < TodoList.Count)
            {
                var item = TodoList[Index];
                item.UpdateText(Text);
                FileManager.SaveTodos(TodoList, FilePath);
                Console.WriteLine("Текст обновлен.");
            }
            else
            {
                Console.WriteLine("Ошибка: неверный индекс задачи.");
            }
        }
    }

    // 4. Команда удаления
    public class DeleteCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; } = null!;
        public string FilePath { get; set; } = "";

        public void Execute()
        {   
            // Проверяем, существует ли задача перед удалением
            if (Index >= 0 && Index < TodoList.Count)
            {
                TodoList.Delete(Index);
                FileManager.SaveTodos(TodoList, FilePath);
                Console.WriteLine("Задача удалена.");
            }
            else
            {
                Console.WriteLine("Ошибка: неверный индекс задачи.");
            }
        }       
    }

    // 5. Команда чтения подробной информации
    public class ReadCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; } = null!;

        public void Execute()
        {
            // Используем индексатор [] вместо старого GetItem
            if (Index >= 0 && Index < TodoList.Count)
            {
                var item = TodoList[Index];
                Console.WriteLine(item.GetFullInfo());
            }
            else
            {
                Console.WriteLine("Ошибка: неверный индекс задачи.");
            }
        }
    }

    // 6. Команда профиля
    public class ProfileCommand : ICommand
    {
        public Profile Profile { get; set; } = null!;
        public string FilePath { get; set; } = "";

        public void Execute()
        {
            Console.WriteLine(Profile.GetInfo());
            FileManager.SaveProfile(Profile, FilePath);
        }
    }

    // 7. Команда выхода
    public class ExitCommand : ICommand
    {
        public void Execute()
        {
            Environment.Exit(0);
        }
    }
    // 8. Команда помощи (вывод красивого списка команд)
    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("  help - список команд");
            Console.WriteLine("  profile - данные пользователя");
            Console.WriteLine("  add \"текст\" - добавить задачу");
            Console.WriteLine("  add -m , --multiline - добавить задачу в несколько строк");
            Console.WriteLine("  view [флаги] - показать задачи в виде таблицы");
            Console.WriteLine("         -i, --index       показать индексы");
            Console.WriteLine("         -s, --status      показать статусы");
            Console.WriteLine("         -d, --update-date показать даты изменения");
            Console.WriteLine("         -a, --all         показать все данные");
            Console.WriteLine("  read <idx> - прочитать полный текст задачи");
            Console.WriteLine("  status <idx> <статус> - изменить статус (NotStarted, InProgress, Completed, Postponed, Failed)");
            Console.WriteLine("  delete <idx> - удалить задачу");
            Console.WriteLine("  update <idx> \"текст\" - обновить текст задачи");
            Console.WriteLine("  exit - выйти");
        }
    }
}