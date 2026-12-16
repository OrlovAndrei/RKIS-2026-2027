﻿using System;
using System.IO;

namespace TodoListApp
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Работу выполнили Нечитайлов и Шишкина\n");

            string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            FileManager.EnsureDataDirectory(dataDir);

            string profilesPath = Path.Combine(dataDir, "profile.csv");

            AppInfo.Profiles = FileManager.LoadProfiles(profilesPath);

            while (AppInfo.CurrentProfileId == null)
            {
                Console.Write("Войти в существующий профиль? [y/n]: ");
                string answer = Console.ReadLine()?.Trim().ToLower();

                if (answer == "y")
                {
                    Console.Write("Логин: ");
                    string login = Console.ReadLine();
                    Console.Write("Пароль: ");
                    string password = Console.ReadLine();

                    Profile found = AppInfo.Profiles.Find(p => p.Login == login && p.Password == password);
                    if (found != null)
                    {
                        AppInfo.CurrentProfileId = found.Id;
                        Console.WriteLine($"Добро пожаловать, {found.FirstName}!");
                    }
                    else
                    {
                        Console.WriteLine("Неверный логин или пароль.");
                    }
                }
                else
                {
                    Console.Write("Логин: ");
                    string login = Console.ReadLine();
                    Console.Write("Пароль: ");
                    string password = Console.ReadLine();
                    Console.Write("Имя: ");
                    string firstName = Console.ReadLine();
                    Console.Write("Фамилия: ");
                    string lastName = Console.ReadLine();
                    Console.Write("Год рождения: ");
                    string birthYear = Console.ReadLine();

                    Profile newProfile = new Profile(login, password, firstName, lastName, birthYear);
                    AppInfo.Profiles.Add(newProfile);
                    FileManager.SaveProfiles(AppInfo.Profiles, profilesPath);

                    AppInfo.CurrentProfileId = newProfile.Id;
                    Console.WriteLine($"Профиль создан. Добро пожаловать, {firstName}!");
                }
            }

            LoadCurrentNotes(dataDir);

            AppInfo.Todos.OnTodoAdded += item => SaveCurrentNotes(dataDir);
            AppInfo.Todos.OnTodoDeleted += item => SaveCurrentNotes(dataDir);
            AppInfo.Todos.OnTodoUpdated += item => SaveCurrentNotes(dataDir);
            AppInfo.Todos.OnStatusChanged += item => SaveCurrentNotes(dataDir);

            Console.WriteLine("\nДля списка команд введите 'help'\n");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();

                ICommand command = CommandParser.Parse(input);

                if (command != null)
                {
                    command.Execute();

                    if (command is AddCommand || command is StatusCommand ||
                        command is DeleteCommand || command is UpdateCommand)
                    {
                        AppInfo.UndoStack.Push(command);
                        AppInfo.RedoStack.Clear();

                    }

                    if (command is ExitCommand) break;

                    if (command is ProfileCommand pc && pc.IsLogout)
                    {
                        AppInfo.CurrentProfileId = null;
                        AppInfo.UndoStack.Clear();
                        AppInfo.RedoStack.Clear();
                        Console.WriteLine("Вы вышли из профиля.");
                        Main();
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Введите 'help'.");
                }
            }
        }

        private static string GetTodosPath(string dataDir)
        {
            return Path.Combine(dataDir, $"todos_{AppInfo.CurrentProfileId}.csv");
        }

        private static void LoadCurrentNotes(string dataDir)
        {
            string path = GetTodosPath(dataDir);
            if (File.Exists(path))
            {
                AppInfo.Notes[AppInfo.CurrentProfileId.Value] = FileManager.LoadTodos(path);
            }
            else
            {
                File.WriteAllText(path, "");
                AppInfo.Notes[AppInfo.CurrentProfileId.Value] = new TodoList();
            }
        }

        private static void SaveCurrentNotes(string dataDir)
        {
            if (AppInfo.CurrentProfileId == null) return;
            FileManager.SaveTodos(AppInfo.Todos, GetTodosPath(dataDir));
        }
    }
}