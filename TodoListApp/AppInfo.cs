
using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public static class AppInfo
    {
        public static TodoList Todos { get; set; } = null!;

        public static List<Profile> Profiles { get; set; }
            = new List<Profile>();

        public static Guid CurrentProfileId { get; set; }

        public static bool ShouldLogout { get; set; }

        public static Profile CurrentProfile
        {
            get => Profiles.Find(p => p.Id == CurrentProfileId)!;
            set
            {
                if (value != null)
                {
                    if (!Profiles.Contains(value))
                        Profiles.Add(value);

                    CurrentProfileId = value.Id;
                }
            }
        }

        public static Stack<ICommand> UndoStack { get; set; }
            = new Stack<ICommand>();

        public static Stack<ICommand> RedoStack { get; set; }
            = new Stack<ICommand>();
    }
}
