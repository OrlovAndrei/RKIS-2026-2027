using TodoListApp;
using TodoListApp.Commands;

Console.WriteLine("Работу выполнили Капинус Илья Алексеевич и Халлыев Тимур Константинович.");

Console.Write("Введите имя: ");
string? firstName = Console.ReadLine();
if (string.IsNullOrWhiteSpace(firstName))
    return;

Console.Write("Введите фамилию: ");
string? lastName = Console.ReadLine();
if (string.IsNullOrWhiteSpace(lastName))
    return;

int birthYear;
while (true)
{
    Console.Write("Введите год рождения: ");
    string? birthYearInput = Console.ReadLine();
    if (birthYearInput is null)
        return;

    if (int.TryParse(birthYearInput, out birthYear))
        break;

    Console.WriteLine("Введите год числом.");
}

Profile profile = new(firstName, lastName, birthYear);
TodoList todoList = new();

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null)
        break;

    ICommand command = CommandParser.Parse(input, todoList, profile);
    command.Execute();

    if (command is ExitCommand)
        break;
}
