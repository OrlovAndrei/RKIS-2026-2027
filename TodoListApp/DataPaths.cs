using System;
using System.IO;

namespace TodoListApp;

/// <summary>
/// Пути к файлам данных приложения.
/// </summary>
public static class DataPaths
{
    public static string DataDirectory { get; } =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

    public static string ProfileFilePath { get; } =
        Path.Combine(DataDirectory, "profile.txt");

    public static string TodoFilePath { get; } =
        Path.Combine(DataDirectory, "todo.csv");
}