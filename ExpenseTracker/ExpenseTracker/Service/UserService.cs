using ExpenseTracker.Models;
using ExpenseTracker.Service.Base;
using ExpenseTracker.Service.Utility;

namespace ExpenseTracker.Service;

public class UserService : BaseService<User>
{
    private static readonly string AppUsersFilePath = UtilityService.GetAppUsersFilePath();
    
    public static User Login(string username, string password)
    {
        var users = GetAll(AppUsersFilePath);

        var user = users.FirstOrDefault(x => x.Username.Equals(username.Trim(), StringComparison.CurrentCultureIgnoreCase));

        if (user == null)
        {
            throw new Exception("Invalid username or password.");
        }

        var passwordIsValid = UtilityService.VerifyHash(password, user.Password);

        if (!passwordIsValid)
        {
            throw new Exception("Invalid username or password.");
        }

        return user;
    }
}