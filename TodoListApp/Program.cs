Console.WriteLine("Работу выполнила Вернигорова");

Console.Write("Введите имя: ");
string name = Console.ReadLine();

Console.Write("Введите фамилию: ");
string surname = Console.ReadLine();

Console.Write("Введите год рождения: ");
int birthYear = int.Parse(Console.ReadLine());

int age = DateTime.Now.Year - birthYear;

Console.WriteLine($"Добавлен пользователь {name} {surname}, возраст - {age}");
