using System;
using System.IO;
using System.Net;

namespace TodoAppList;

static public class FileManager
{

    static public string data_dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"data");
    static public string profile_file_name = "profile.txt";
    static public string todos_file_name = "todo.csv";

    static public string profile_file_path = Path.Combine(data_dir,profile_file_name);

    static public string todos_file_path = Path.Combine(data_dir,todos_file_name);
    static public void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }
    static public void SaveProfile(Profile profile, string data_dir)
    {
        string profile_file = Path.Combine(data_dir,profile_file_name);
        File.WriteAllLines(profile_file,new string[] {profile.FirstName,profile.LastName,profile.BirthYear.ToString()});
    }

    static public Profile LoadProfile(string data_dir)
    {
        string profile_file = Path.Combine(data_dir,profile_file_name);
        string[] profile_data = new string[3];
        profile_data = File.ReadAllLines(profile_file);
        return new Profile(profile_data[0],profile_data[1],int.Parse(profile_data[2]));
    }

    static public void SaveTodos(TodoList todos, string data_dir)
    {
        string todos_file = Path.Combine(data_dir,todos_file_name);
        string[] csv_lines = new string[todos.TaskAmount];
        for(int i = 0;i < todos.TaskAmount; i++)
        {
            TodoItem item = todos.GetItem(i);
            csv_lines[i] = $"{i};{item.Text};{item.status};{item.LastUpdate}";

        }
        File.WriteAllLines(todos_file,csv_lines);
    }
    static public TodoList LoadTodos(string data_dir)
    {
        string todos_file = Path.Combine(data_dir,todos_file_name);
        string[] csv_lines = File.ReadAllLines(todos_file);
        TodoList todos = new TodoList();
        foreach(string line in csv_lines)
        {
            string[] parsed_line = line.Split(";");
            todos.Add(new TodoItem(parsed_line[1],Enum.Parse<TodoItem.TodoStatus>(parsed_line[2]),DateTime.Parse(parsed_line[3])));
        }
        return todos;

    }

}
