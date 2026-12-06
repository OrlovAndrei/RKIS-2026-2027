using System;
using System.Collections.Generic;
using System.IO;

static class AppInfo
{
    public static List<Profile> Profiles { get; set; } = new List<Profile>();
    public static Guid? CurrentProfileId { get; set; }
    public static Dictionary<Guid, List<TodoItem>> TodosByUser { get; set; } = new Dictionary<Guid, List<TodoItem>>();
    public static string DataDirPath { get; set; } = "";
    public static string ProfilesFilePath { get; set; } = "";
    public static Stack<ICommand> UndoStack { get; set; } = new Stack<ICommand>();
    public static Stack<ICommand> RedoStack { get; set; } = new Stack<ICommand>();

    public static Profile? CurrentProfile
    {
        get
        {
            if (CurrentProfileId == null)
            {
                return null;
            }

            foreach (Profile profile in Profiles)
            {
                if (profile.Id == CurrentProfileId.Value)
                {
                    return profile;
                }
            }

            return null;
        }
    }

    public static TodoList Todos
    {
        get
        {
            if (CurrentProfileId != null && TodosByUser.ContainsKey(CurrentProfileId.Value))
            {
                return new TodoList(TodosByUser[CurrentProfileId.Value]);
            }

            return new TodoList();
        }
    }

    public static string TodoFilePath
    {
        get
        {
            if (CurrentProfileId == null || string.IsNullOrEmpty(DataDirPath))
            {
                return "";
            }

            return Path.Combine(DataDirPath, $"todos_{CurrentProfileId.Value}.csv");
        }
    }

    public static void ClearHistory()
    {
        UndoStack.Clear();
        RedoStack.Clear();
    }
}
