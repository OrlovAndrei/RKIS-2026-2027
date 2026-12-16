Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Работу выполнил Балтабаев, группа ИСИТ-2122");

Console.Write("Введите имя: ");
string firstName = Console.ReadLine() ?? "";
Console.Write("Введите фамилию: ");
string lastName = Console.ReadLine() ?? "";
Console.Write("Введите год рождения: ");
int birthYear = Convert.ToInt32(Console.ReadLine());
int age = DateTime.Now.Year - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
