using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public static class AppInfo
    {
        public static List<Profile> Profiles { get; set; } = new List<Profile>();
        public static Guid? CurrentProfileId { get; set; }

        public static Dictionary<Guid, TodoList> Notes { get; set; } = new Dictionary<Guid, TodoList>();

        public static Stack<ICommand> UndoStack { get; set; } = new Stack<ICommand>();
        public static Stack<ICommand> RedoStack { get; set; } = new Stack<ICommand>();

        public static Profile CurrentProfile
        {
            get
            {
                if (CurrentProfileId == null) return null;
                return Profiles.Find(p => p.Id == CurrentProfileId.Value);
            }
        }

        public static TodoList Todos
        {
            get
            {
                if (CurrentProfileId == null) return null;
                if (!Notes.ContainsKey(CurrentProfileId.Value))
                    Notes[CurrentProfileId.Value] = new TodoList();
                return Notes[CurrentProfileId.Value];
            }
        }
    }
}