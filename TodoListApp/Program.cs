﻿using System;

namespace TodoListApp
{
    class Program
    {
        private const string AppName = "TodoListApp";

        static void Main(string[] args)
        {
            Profile userProfile = new Profile(
                "Виталий",
                "Слесарев",
                2004
            );

            TodoList todoList = new TodoList();

            Console.WriteLine(
                $"{AppName} запущен (Command режим). Введите 'help' для списка команд."
            );

            bool isRunning = true;

            while (isRunning)
            {
                Console.Write("\nВведите команду: ");

                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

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