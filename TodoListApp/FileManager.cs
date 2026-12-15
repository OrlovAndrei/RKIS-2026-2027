using System;
using System.IO;

namespace TodoListApp
{
    public static class FileManager
    {
        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
        }

        public static void SaveProfile(Profile profile, string filePath)
        {
            
        }

        public static Profile LoadProfile(string filePath)
        {
            
            return null;
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            
        }

        public static TodoList LoadTodos(string filePath)
        {
            
            return null;
        }


    }


    
}