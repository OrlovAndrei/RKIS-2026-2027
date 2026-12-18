public sealed class ProfileCommand : ICommand
{
    public Profile Profile { get; set; } = null!;
    public void Execute()
    {
        Console.Write("Имя: "); string first = Console.ReadLine() ?? "";
        Console.Write("Фамилия: "); string last = Console.ReadLine() ?? "";
        Console.Write("Год рождения: ");
        if (!int.TryParse(Console.ReadLine(), out int year) || year < 1 || year > DateTime.Now.Year ||
            string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
            throw new ArgumentException("Неверные данные профиля.");
        Profile.FirstName = first;
        Profile.LastName = last;
        Profile.BirthYear = year;
        Console.WriteLine(Profile.GetInfo());
        FileManager.SaveProfile(Profile, Program.ProfilePath);
    }
}
