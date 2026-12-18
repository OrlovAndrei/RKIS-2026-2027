internal static class CommandArguments
{
    internal static (string Command, string Arguments) SplitCommand(string input)
    {
        string[] parts = input.Trim().Split(
            (char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);

        return parts.Length switch
        {
            0 => ("", ""),
            1 => (parts[0].ToLowerInvariant(), ""),
            _ => (parts[0].ToLowerInvariant(), parts[1].Trim())
        };
    }

    internal static bool IsMultiline(string arguments)
    {
        return arguments is "--multiline" or "--multi-line" or "-m";
    }

    internal static bool TryReadText(string arguments, out string text)
    {
        text = "";
        if (arguments.Length < 2 || arguments[0] != '"' || arguments[^1] != '"')
        {
            return false;
        }

        text = arguments[1..^1];
        return !string.IsNullOrWhiteSpace(text);
    }

    internal static bool TryReadIndex(string arguments, out int index)
    {
        index = -1;
        if (!int.TryParse(arguments, out int number) || number < 1)
        {
            return false;
        }

        index = number - 1;
        return true;
    }

    internal static bool TryReadUpdate(string arguments, out int index, out string text)
    {
        index = -1;
        text = "";
        string[] parts = arguments.Split(
            (char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);

        return parts.Length == 2
            && TryReadIndex(parts[0], out index)
            && TryReadText(parts[1].Trim(), out text);
    }

    internal static bool TryReadViewFlags(
        string arguments, out bool showIndex, out bool showStatus, out bool showDate)
    {
        showIndex = false;
        showStatus = false;
        showDate = false;

        foreach (string flag in arguments.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            string flags = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.Length > 1 && flag[0] == '-' && flag[1] != '-' => flag[1..],
                _ => ""
            };

            if (flags.Length == 0)
            {
                return false;
            }

            foreach (char option in flags)
            {
                switch (option)
                {
                    case 'i':
                        showIndex = true;
                        break;
                    case 's':
                        showStatus = true;
                        break;
                    case 'd':
                        showDate = true;
                        break;
                    case 'a':
                        showIndex = showStatus = showDate = true;
                        break;
                    default:
                        return false;
                }
            }
        }

        return true;
    }
}
