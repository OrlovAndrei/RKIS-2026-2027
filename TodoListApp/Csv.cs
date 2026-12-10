using System.Text;

internal static class Csv
{
    public static string Field(string text)
        => "\"" + text.Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\"", "\"\"") + "\"";

    public static string[] Parse(string line)
    {
        var fields = new List<string>();
        var value = new StringBuilder();
        bool inQuotes = false;
        bool closedQuote = false;
        for (int i = 0; i < line.Length; i++)
        {
            char ch = line[i];
            if (inQuotes)
            {
                if (ch != '"')
                    value.Append(ch);
                else if (i + 1 < line.Length && line[i + 1] == '"')
                {
                    value.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = false;
                    closedQuote = true;
                }
            }
            else if (ch == ';')
            {
                fields.Add(closedQuote ? Decode(value.ToString()) : value.ToString());
                value.Clear();
                closedQuote = false;
            }
            else if (ch == '"' && value.Length == 0 && !closedQuote)
                inQuotes = true;
            else if (closedQuote || ch == '"')
                throw new FormatException("Неожиданный символ в CSV.");
            else
                value.Append(ch);
        }

        if (inQuotes)
            throw new FormatException("Незакрытые кавычки в CSV.");
        fields.Add(closedQuote ? Decode(value.ToString()) : value.ToString());
        return fields.ToArray();
    }

    private static string Decode(string text)
    {
        var result = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] != '\\' || i + 1 == text.Length)
            {
                result.Append(text[i]);
                continue;
            }

            switch (text[i + 1])
            {
                case '\\': result.Append('\\'); i++; break;
                case 'n': result.Append('\n'); i++; break;
                case 'r': result.Append('\r'); i++; break;
                default: result.Append('\\'); break;
            }
        }

        return result.ToString();
    }
}
