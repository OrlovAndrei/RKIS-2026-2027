using System;
using System.Runtime.CompilerServices;

string name;
string lastName;
int yearOfBirth;
int year = DateTime.Now.Year;

Console.WriteLine("Работу выполнили Береснев Роман и Кузнецов Александр");
Console.Write("Введите свое имя: ");
name = Console.ReadLine() ?? "";

Console.Write("Введите свою фамилию: ");
lastName = Console.ReadLine() ?? "";

// fix 1: защита от нечислового ввода и от нереальных годов
while (true)
{
    Console.Write("Введите свой год рождения: ");
    string input = Console.ReadLine() ?? "";
    if (int.TryParse(input, out yearOfBirth) && yearOfBirth > 1900 && yearOfBirth <= year)
        break;
    Console.WriteLine($"Ошибка: введите корректный год рождения (от 1900 до {year}).");
}

int age = year - yearOfBirth;
Console.WriteLine($"Добавлен пользователь с именем: {name} {lastName}\nВ возрасте: {age}");

List<string> todos = new List<string>();
bool running = true;

List<bool> statuses = new List<bool>();
List<string> dates = new List<string>();
while (running)
{
    Console.Write("Введите команду: ");
    string userInput = Console.ReadLine() ?? "";

    switch (userInput)
    {
        case "exit":
            Console.WriteLine("Завершение работы программы");
            running = false;
            break;

        case "help":
            Console.WriteLine("help — выводит это сообщение.");
            Console.WriteLine("profile — выводит данные пользователя в формате: <Имя> <Фамилия>, <Год рождения>.");
            Console.WriteLine("add — добавляет новую задачу. Формат ввода: add  \"текст задачи\".");
            Console.WriteLine("view — выводит все задачи из массива.");
            Console.WriteLine("complete номер задачи — отмечает задачу под введеннным номером как выполненую.");
            Console.WriteLine("exit — завершает цикл и останавливает выполнение программы.");
            break;

        case "profile":
            // fix 2: было {age}, а help обещает год рождения
            Console.WriteLine($"{name} {lastName}, {yearOfBirth}");
            break;

        case string s when s.StartsWith("add "):
            string raw = s.Substring(4).Trim();
            if (raw.Length >= 2 && raw.StartsWith("\"") && raw.EndsWith("\""))
            {
                string task = raw.Substring(1, raw.Length - 2);
                todos.Add(task);
                statuses.Add(false);
                dates.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")); // дата и время
                Console.WriteLine($"Добавлено: {task}");
            }
            else
            {
                Console.WriteLine("Ошибка: текст задачи должен быть в кавычках. Пример: add \"купить хлеб\"");
            }
            break;

        case "view":
            if (todos.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                break;
            }
            for (int i = 0; i < todos.Count; i++){
                //обращаемя к номеру по i в массиве statuses и если по этому номеру есть отметка, 
                //что это выполнено, то отмечаем это, и потом в else пишем 
                Console.WriteLine($"[{i + 1}] {todos[i]} | {(statuses[i] ? "Выполнено" : "Не выполнено")} | {dates[i]}");
            }
            break;
        case string s when s.StartsWith("done "): // точно такая же конструкция как и у "add"
            string ra = s.Substring(5).Trim(); 
            int j = int.Parse(ra);
            statuses[j - 1] = true;
            break;
        case string s when s.StartsWith("delete "): 
            string r = s.Substring(7).Trim();
            int k = int.Parse(r);
            todos.RemoveAt(k - 1); // .RemoveAt это метод который удаляет эл-т и сдвигает все оставшиеся эл-ы влево
            statuses.RemoveAt(k - 1);
            dates.RemoveAt(k - 1);
            break;
        default:
            Console.WriteLine("Неизвестная команда, введите help для вывода списка команд");
            break;
    }
}