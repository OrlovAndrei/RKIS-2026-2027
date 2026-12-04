using System;
using System.Collections.Generic;
using System.IO;

namespace TodoListApp
{
    public static class AppInfo
    {
        public static List<Profile> Profiles { get; set; } = new List<Profile>();
        public static Guid? CurrentProfileId { get; set; }
        public static Dictionary<Guid, List<TodoItem>> TodosByUser { get; set; } = new Dictionary<Guid, List<TodoItem>>();

        public static TodoList Todos { get; set; }

        public static Profile CurrentProfile
        {
            get
            {
                if (!CurrentProfileId.HasValue)
                    return null;

                foreach (Profile profile in Profiles)
                {
                    if (profile.Id == CurrentProfileId.Value)
                        return profile;
                }

                return null;
            }
        }

        public static string DataDirPath { get; set; }
        public static string ProfileFilePath { get; set; }

        public static string TodoFilePath =>
            CurrentProfileId.HasValue && !string.IsNullOrWhiteSpace(DataDirPath)
                ? Path.Combine(DataDirPath, $"todos_{CurrentProfileId.Value}.csv")
                : null;

        public static Stack<ICommand> UndoStack { get; set; } = new Stack<ICommand>();
        public static Stack<ICommand> RedoStack { get; set; } = new Stack<ICommand>();

        public static void ClearHistory()
        {
            UndoStack.Clear();
            RedoStack.Clear();
        }
    }
}
