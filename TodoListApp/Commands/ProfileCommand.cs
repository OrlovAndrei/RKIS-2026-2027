class ProfileCommand : ChangeCommand
{
    private Profile Profile => AppInfo.CurrentProfile;

    public ProfileCommand()
    {
    }

    protected override void Apply()
    {
        if (Profile.BirthYear != 0)
        {
            Console.WriteLine(Profile.GetInfo());
            return;
        }

        Console.Write("Имя: ");
        string firstName = Console.ReadLine() ?? "";
        Console.Write("Фамилия: ");
        string lastName = Console.ReadLine() ?? "";
        Console.Write("Год рождения: ");
        if (!int.TryParse(Console.ReadLine(), out int birthYear) ||
            birthYear < 1 || birthYear > DateTime.Now.Year ||
            string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Некорректные данные профиля.");

        Profile.Set(firstName, lastName, birthYear);
        Console.WriteLine(Profile.GetInfo());
    }

}
