internal static class ProfileInput
{
    public static Profile? Read()
    {
        Console.Write("Имя: ");
        string? firstName = Console.ReadLine()?.Trim();
        if (firstName is null)
            return null;
        Console.Write("Фамилия: ");
        string? lastName = Console.ReadLine()?.Trim();
        if (lastName is null)
            return null;
        Console.Write("Год рождения: ");
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            !int.TryParse(Console.ReadLine(), out int birthYear) || birthYear < 1 || birthYear > DateTime.Now.Year)
        {
            Console.WriteLine("Проверьте имя, фамилию и год рождения.");
            return null;
        }

        return new Profile(firstName, lastName, birthYear);
    }
}
