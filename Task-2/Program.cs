
using Task_2;

User user = new();
user.FirstName = "Nemat";
user.LastName = "M";
user.UserName = "nemat123";
user.Password = "********";

user.Login();
Console.WriteLine(user.GetFullInfo());
user.Logout();