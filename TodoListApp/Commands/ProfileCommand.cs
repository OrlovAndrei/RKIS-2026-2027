using System;

public class ProfileCommand : ICommand
{
    public Profile Profile { get; set; } = null!;
    public string ProfileFilePath { get; set; } = string.Empty;
    public string? NewFirstName { get; set; }
    public string? NewLastName { get; set; }
    public int? NewBirthYear { get; set; }

    public void Execute()
    {
        if (!string.IsNullOrWhiteSpace(NewFirstName) &&
            !string.IsNullOrWhiteSpace(NewLastName) &&
            NewBirthYear.HasValue)
        {
            Profile.FirstName = NewFirstName;
            Profile.LastName = NewLastName;
            Profile.BirthYear = NewBirthYear.Value;
        }

        FileManager.SaveProfile(Profile, ProfileFilePath);
        Console.WriteLine(Profile.GetInfo());
    }
}