using System;

namespace TodoAppList;

public class Profile
{
    private string FirstName { get; }
    private string LastName {get;}
    private int BirthYear{get;}


    public Profile(string firstName, string lastName, int birthYear)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }
    public string GetInfo()
    {
        return $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
    }
}
