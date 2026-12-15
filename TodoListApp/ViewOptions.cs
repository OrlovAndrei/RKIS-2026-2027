class ViewOptions
{
    public bool Index { get; private set; }
    public bool Status { get; private set; }
    public bool Date { get; private set; }

    public static ViewOptions Parse(string arguments)
    {
        var options = new ViewOptions();
        foreach (string flag in arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string letters = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.StartsWith('-') && flag.Length > 1 => flag[1..],
                _ => throw new ArgumentException($"Ожидается флаг, получено {flag}")
            };
            foreach (char letter in letters)
            {
                switch (letter)
                {
                    case 'i': options.Index = true; break;
                    case 's': options.Status = true; break;
                    case 'd': options.Date = true; break;
                    case 'a': options.Index = options.Status = options.Date = true; break;
                    default: throw new ArgumentException($"Неизвестный флаг {flag}");
                }
            }
        }
        return options;
    }
}
