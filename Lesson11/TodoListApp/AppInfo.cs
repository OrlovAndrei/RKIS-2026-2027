using System;
using System.Collections.Generic;
using TodoListApp.Commands;

namespace TodoListApp
{
    public static class AppInfo
    {
        public static List<Profile> Profiles { get; set; } = new List<Profile>();
        public static Guid? CurrentProfileId { get; set; }
        public static Dictionary<Guid, TodoList> TodosByUser { get; set; } = new Dictionary<Guid, TodoList>();
        public static Stack<ICommand> UndoStack { get; set; } = new Stack<ICommand>();
        public static Stack<ICommand> RedoStack { get; set; } = new Stack<ICommand>();
        public static string DataDir { get; set; }

        public static Profile CurrentProfile
        {
            get
            {
                if (!CurrentProfileId.HasValue) return null;
                foreach (Profile p in Profiles)
                {
                    if (p.Id == CurrentProfileId.Value) return p;
                }
                return null;
            }
        }

        public static TodoList Todos
        {
            get
            {
                if (!CurrentProfileId.HasValue) return null;
                if (TodosByUser.TryGetValue(CurrentProfileId.Value, out TodoList list))
                {
                    return list;
                }
                return null;
            }
        }
    }
}
