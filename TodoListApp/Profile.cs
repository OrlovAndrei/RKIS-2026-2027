using System;

public class Profile
{
    private string firstName;
    private string lastName;
    private int birthYear;

    public string FirstName
    {
        get => firstName;
        set => firstName = value;
    }

    public string LastName
    {
        get => lastName;
        set => lastName = value;
    }

    public int BirthYear
    {
        get => birthYear;
        set => birthYear = value;
    }

    public Profile(string firstName, string lastName, int birthYear)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.birthYear = birthYear;
    }

    public string GetInfo()
    {
        int age = DateTime.Now.Year - BirthYear;
        return $"{FirstName} {LastName}, возраст {age}";
    }
}