using ExpenseTracker.Models;
using ExpenseTracker.Service.Base;
using ExpenseTracker.Service.Utility;

namespace ExpenseTracker.Service.Seed;

public class SeedService : BaseService<User>
{
    private const string SeedUsername = "admin";
    private const string SeedPassword = "admin";
    private const string SeedCurrency = "NRP";
    
    private static readonly string AppUsersFilePath = UtilityService.GetAppUsersFilePath();
    private static readonly string AppDataDirectoryPath = UtilityService.GetAppDirectoryPath();

    public static void SeedUser()
    {
        var users = GetAll(AppUsersFilePath);

        if (users.Count != 0) return;
		
        var user = new User
        {
            Id = GetIdValue(users),
            Username = SeedUsername,
            Password = UtilityService.HashSecret(SeedPassword),
            Currency = SeedCurrency
        };
			
        Create(user);
    }

    private static void Create(User user)
    {
        if (string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Password))
        {
            throw new Exception("Please insert correct and valid input for each of the fields.");
        }

        var users = GetAll(AppUsersFilePath);

        var usernameExists = users.Any(x => x.Username == user.Username);

        if (usernameExists)
        {
            throw new Exception("A username already exists, please choose any other username.");
        }

        var userModel = new User
        {
            Id = GetIdValue(users),
            Username = user.Username,
            Password = user.Password,
            Currency = user.Currency
        };

        users.Add(userModel);

        SaveAll(users, AppDataDirectoryPath, AppUsersFilePath);
    }
}