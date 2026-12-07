using System;
using System.IO;

Console.WriteLine("Работу выполнили Деркач и Остапенко");


string dataDir = "Data";
string profileFile = Path.Combine(dataDir, "profile.txt");
string todoFile = Path.Combine(dataDir, "todo.csv");


FileManager.EnsureDataDirectory(dataDir);

Profile userProfile = FileManager.LoadProfile(profileFile);
if (userProfile == null)
{
    Console.WriteLine("Введите вашу фамилию");
    string lastName = Console.ReadLine() ?? "";
    Console.WriteLine("Введите ваше имя");
    string firstName = Console.ReadLine() ?? "";
    Console.WriteLine("Введите год рождения");
    int year = int.Parse(Console.ReadLine() ?? "0");

    userProfile = new Profile(firstName, lastName, year);
    FileManager.SaveProfile(userProfile, profileFile);
}
else
{
    Console.WriteLine($"С возвращением, {userProfile.FirstName}!");
}

TodoList taskList = FileManager.LoadTodos(todoFile);


while (true)
{
    Console.Write("Введите команду: ");
    string input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;

    ICommand command = CommandParser.Parse(input, taskList, userProfile, todoFile, profileFile);
    command?.Execute();
}