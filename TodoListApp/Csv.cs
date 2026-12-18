using System.Text;

namespace TodoListApp;

internal static class Csv
{
    public static string Escape(string value) =>
        "\"" + value.Replace("\\", "\\\\").Replace("\"", "\"\"")
            .Replace("\r", "\\r").Replace("\n", "\\n") + "\"";

    public static List<string> ReadRow(string line)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        bool insideQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char current = line[i];
            if (current == '"')
            {
                if (insideQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    field.Append('"');
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (current == ';' && !insideQuotes)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else if (current == '\\' && insideQuotes && i + 1 < line.Length)
            {
                switch (line[i + 1])
                {
                    case 'n':
                        field.Append('\n');
                        i++;
                        break;
                    case 'r':
                        field.Append('\r');
                        i++;
                        break;
                    case '\\':
                        field.Append('\\');
                        i++;
                        break;
                    default:
                        field.Append(current);
                        break;
                }
            }
            else
            {
                field.Append(current);
            }
        }

        if (insideQuotes)
            throw new FormatException("Не закрыты кавычки в строке CSV.");

        fields.Add(field.ToString());
        return fields;
    }
}
