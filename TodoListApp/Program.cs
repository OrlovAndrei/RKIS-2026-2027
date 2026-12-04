﻿using System;
using System.IO;

namespace TodoListApp
{
    class Program
    {
        private const string AppName = "TodoListApp";

        static void Main(string[] args)
        {
            string dataDirectory = Path.Combine(
                Directory.GetCurrentDirectory(),
                "data"
            );

            FileManager.EnsureDataDirectory(dataDirectory);

            Profile userProfile;

            if (File.Exists(FileManager.ProfileFilePath))
            {
                userProfile = FileManager.LoadProfile(
                    FileManager.ProfileFilePath
                );

                if (userProfile == null)
                {
                    Console.WriteLine(
                        "Не удалось загрузить профиль. Создаётся новый."
                    );

                    userProfile = new Profile(
                        "Виталий",
                        "Слесарев",
                        2004
                    );

                    FileManager.SaveProfile(
                        userProfile,
                        FileManager.ProfileFilePath
                    );
                }
            }
            else
            {
                userProfile = new Profile(
                    "Виталий",
                    "Слесарев",
                    2004
                );

                FileManager.SaveProfile(
                    userProfile,
                    FileManager.ProfileFilePath
                );
            }

            TodoList todoList;

            if (File.Exists(FileManager.TodoFilePath))
            {
                todoList = FileManager.LoadTodos(
                    FileManager.TodoFilePath
                );
            }
            else
            {
                todoList = new TodoList();

                FileManager.SaveTodos(
                    todoList,
                    FileManager.TodoFilePath
                );
            }

            Console.WriteLine(
                $"{AppName} запущен. Введите 'help' для списка команд."
            );

            Console.WriteLine(
                $"Загружено задач: {todoList.Count}"
            );

            bool isRunning = true;

            while (isRunning)
            {
                Console.Write("\nВведите команду: ");

                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                ICommand command = CommandParser.Parse(
                    input,
                    todoList,
                    userProfile
                );

                command.Execute();

                if (command is ExitCommand)
                {
                    isRunning = false;
                }
            }
        }
    }
}