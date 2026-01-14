using System;

namespace Task_2;

public class User
{
    public string FirstName {get ; set;} = " ";
    public string LastName {get ; set;} = " ";
    public string UserName { get ; set;} = " ";
    public string Password {get ; set;} = " ";

    public void Login()
    {
        Console.WriteLine($"User {UserName} logged in.");
    }

    public void Logout()
    {
        Console.WriteLine($"User {UserName} logged out.");
    }

    public string GetFullInfo()
    {
        return $"Full Name: {FirstName} {LastName}, Username: {UserName}";
    }
}
