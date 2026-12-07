using System;
using System.Collections.Generic;
using System.IO;

namespace TodoListApp
{
    /// <summary>
    /// Общее состояние приложения: профили, текущий пользователь, его задачи и история команд.
    /// </summary>
    public static class AppInfo
    {
        public static List<Profile> Profiles { get; } = new List<Profile>();

        public static Guid? CurrentProfileId { get; set; }

        public static Profile CurrentProfile { get; set; }

        /// <summary>Задачи всех загруженных профилей. Ключ — Id пользователя.</summary>
        public static Dictionary<Guid, TodoList> TodosByProfile { get; } = new Dictionary<Guid, TodoList>();

        /// <summary>Задачи текущего профиля.</summary>
        public static TodoList Todos =>
            CurrentProfileId.HasValue && TodosByProfile.TryGetValue(CurrentProfileId.Value, out TodoList list)
                ? list
                : null;

        public static Stack<ICommand> UndoStack { get; } = new Stack<ICommand>();
        public static Stack<ICommand> RedoStack { get; } = new Stack<ICommand>();

        public static string CurrentTodosFilePath =>
            CurrentProfileId.HasValue ? FileManager.GetTodosFilePath(CurrentProfileId.Value) : null;

        /// <summary>Выполняет команду и запоминает её в истории, если она изменяет данные.</summary>
        public static void ExecuteCommand(ICommand command)
        {
            if (command == null)
            {
                return;
            }

            command.Execute();

            if (command is CommandBase baseCommand && baseCommand.CanUndo && baseCommand.HasEffect)
            {
                UndoStack.Push(command);
                RedoStack.Clear();
            }
        }

        public static void SaveTodos()
        {
            if (Todos != null && CurrentTodosFilePath != null)
            {
                FileManager.SaveTodos(Todos, CurrentTodosFilePath);
            }
        }

        public static void ResetHistory()
        {
            UndoStack.Clear();
            RedoStack.Clear();
        }

        /// <summary>Вход в профиль: подгружает задачи пользователя и сбрасывает историю.</summary>
        public static void Login(Profile profile)
        {
            if (profile == null)
            {
                return;
            }

            CurrentProfile = profile;
            CurrentProfileId = profile.Id;

            if (!TodosByProfile.TryGetValue(profile.Id, out TodoList list))
            {
                string filePath = FileManager.GetTodosFilePath(profile.Id);
                list = File.Exists(filePath) ? FileManager.LoadTodos(filePath) : new TodoList();

                SubscribeToChanges(list);
                TodosByProfile[profile.Id] = list;

                if (!File.Exists(filePath))
                {
                    FileManager.SaveTodos(list, filePath);
                }
            }

            ResetHistory();
        }

        /// <summary>
        /// Подписывает хранилище на изменения списка задач. После этого
        /// добавление/удаление/обновление/смена статуса сохраняются автоматически.
        /// </summary>
        private static void SubscribeToChanges(TodoList list)
        {
            list.OnTodoAdded += FileManager.SaveTodoList;
            list.OnTodoDeleted += FileManager.SaveTodoList;
            list.OnTodoUpdated += FileManager.SaveTodoList;
            list.OnStatusChanged += FileManager.SaveTodoList;
        }

        /// <summary>Выход из профиля. Сами задачи остаются в памяти и в файлах.</summary>
        public static void Logout()
        {
            CurrentProfile = null;
            CurrentProfileId = null;
            ResetHistory();
        }
    }
}