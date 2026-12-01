using System;

namespace TodoListApp
{
    class Program
    {
        
        private const int InitialArraySize = 10;
        private const int ArrayGrowthFactor = 2;
        private const string DateFormat = "dd.MM.yyyy HH:mm";

        static void Main(string[] args)
        {
            Console.WriteLine("работу выполнил Горячев В.Д.");

            //массивы
            string[] todos = new string[InitialArraySize];
            bool[] statuses = new bool[InitialArraySize];
            DateTime[] dates = new DateTime[InitialArraySize];
            int count = 0; 

            ShowMenu();

            // Основа проги
            while (true)
            {
                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToLower();

                if (command == "exit")
                {
                    break;
                }
                else if (command == "add" && parts.Length > 1)
                {
                    string taskText = string.Join(" ", parts, 1, parts.Length - 1);
                    AddTask(taskText, ref todos, ref statuses, ref dates, ref count);
                }
                else if (command == "view")
                {
                    ViewTasks(todos, statuses, dates, count);
                }
                else if (command == "done" && parts.Length > 1)
                {
                    if (int.TryParse(parts[1], out int idx)) DoneTask(idx, ref statuses, ref dates, count);
                    else Console.WriteLine("Индекс должен быть числом.");
                }
                else if (command == "delete" && parts.Length > 1)
                {
                    if (int.TryParse(parts[1], out int idx)) DeleteTask(idx, ref todos, ref statuses, ref dates, ref count);
                    else Console.WriteLine("Индекс должен быть числом.");
                }
                else if (command == "update" && parts.Length > 2)
                {
                    if (int.TryParse(parts[1], out int idx))
                    {
                        // Собираем текст обратно (если он был в кавычках, split их уберет)
                        string newText = string.Join(" ", parts, 2, parts.Length - 2).Trim('"');
                        UpdateTask(idx, newText, ref todos, ref dates, count);
                    }
                    else
                    {
                        Console.WriteLine("Индекс должен быть числом.");
                    }
                }
                else
                {
                    Console.WriteLine("Неизвестная команда или неверный формат.");
                }
            }
        }

        // Вынос меню в отдельный метод
        static void ShowMenu()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("add <текст> - добавить задачу");
            Console.WriteLine("view - показать задачи");
            Console.WriteLine("done <индекс> - отметить выполненной");
            Console.WriteLine("delete <индекс> - удалить задачу");
            Console.WriteLine("update <индекс> \"новый текст\" - обновить текст");
            Console.WriteLine("exit - выход");
        }

                // Метод для расширения массивов
        static void ExpandArrays(ref string[] todos, ref bool[] statuses, ref DateTime[] dates, int currentCount)
        {
            int newSize = todos.Length * ArrayGrowthFactor;
            
            Array.Resize(ref todos, newSize);
            Array.Resize(ref statuses, newSize);
            Array.Resize(ref dates, newSize);
        }

        // Обработка add
        static void AddTask(string taskText, ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int count)
        {
            if (count >= todos.Length)
            {
                ExpandArrays(ref todos, ref statuses, ref dates, count);
            }

            todos[count] = taskText;
            statuses[count] = false;
            dates[count] = DateTime.Now;
            count++;
            
            Console.WriteLine("Задача добавлена.");
        }

                //команда view
        static void ViewTasks(string[] todos, bool[] statuses, DateTime[] dates, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                string statusText = statuses[i] ? "сделано" : "не сделано";
                string dateText = dates[i].ToString(DateFormat);
                Console.WriteLine($"{i} {todos[i]} {statusText} {dateText}");
            }
        }

                //команда done
        static void DoneTask(int index, ref bool[] statuses, ref DateTime[] dates, int count)
        {
            if (index >= 0 && index < count)
            {
                statuses[index] = true;
                dates[index] = DateTime.Now;
                Console.WriteLine($"Задача {index} отмечена как выполненная.");
            }
            else
            {
                Console.WriteLine("Неверный индекс задачи.");
            }
        }

        //команда delete
        static void DeleteTask(int index, ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int count)
        {
            if (index >= 0 && index < count)
            {
                // Сдвигаем все элементы влево
                for (int i = index; i < count - 1; i++)
                {
                    todos[i] = todos[i + 1];
                    statuses[i] = statuses[i + 1];
                    dates[i] = dates[i + 1];
                }
                
                // Очищаем последний элемент (не обязательно, но полезно)
                todos[count - 1] = null;
                statuses[count - 1] = false;
                dates[count - 1] = default;

                count--;
                Console.WriteLine($"Задача {index} удалена.");
            }
            else
            {
                Console.WriteLine("Неверный индекс задачи.");
            }
        }

        // команда update 
        static void UpdateTask(int index, string newText, ref string[] todos, ref DateTime[] dates, int count)
        {
            if (index >= 0 && index < count)
            {
                todos[index] = newText;
                dates[index] = DateTime.Now;
                Console.WriteLine($"Задача {index} обновлена.");
            }
            else
            {
                Console.WriteLine("Неверный индекс задачи.");
            }

            
        }
 


    }




}
