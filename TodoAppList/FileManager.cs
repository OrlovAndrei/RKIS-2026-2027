using System;
using System.IO;

namespace TodoAppList;

static public class FileManager
{
    static public void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }
    static public void SaveProfile(Profile profile, string filePath)
    {
        File.WriteAllLines(filePath,new string[] {profile.FirstName,profile.LastName,profile.BirthYear.ToString()});
    }

    static public Profile LoadProfile(string filePath)
    {
        string[] profile_data = new string[3];
        profile_data = File.ReadAllLines(filePath);
        return new Profile(profile_data[0],profile_data[1],int.Parse(profile_data[2]));
    }
}
