public sealed class ProfileCommand : RecordableCommand
{
    private string? FirstName;
    private string? LastName;
    private int BirthYear;
    protected override void Perform()
    {
        if (FirstName is null)
        {
            Console.Write("Имя: "); FirstName = Console.ReadLine() ?? "";
            Console.Write("Фамилия: "); LastName = Console.ReadLine() ?? "";
            Console.Write("Год рождения: ");
            if (!int.TryParse(Console.ReadLine(), out int year)) throw new ArgumentException("Неверный год.");
            BirthYear = year;
        }
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) ||
            BirthYear < 1 || BirthYear > DateTime.Now.Year) throw new ArgumentException("Неверные данные профиля.");
        AppInfo.CurrentProfile.FirstName = FirstName;
        AppInfo.CurrentProfile.LastName = LastName!;
        AppInfo.CurrentProfile.BirthYear = BirthYear;
        Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    }
}
