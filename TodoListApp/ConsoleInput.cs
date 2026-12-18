internal static class ConsoleInput
{
    internal static string? ReadName(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine()?.Trim();
            if (value is null || value.Length > 0)
                return value;

            Console.WriteLine("Поле не может быть пустым.");
        }
    }

    internal static int IncompleteInput()
    {
        Console.Error.WriteLine("Ввод завершён до заполнения данных.");
        return 1;
    }
}
