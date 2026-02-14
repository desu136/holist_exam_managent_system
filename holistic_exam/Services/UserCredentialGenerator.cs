using HEMS.Data;
using System.Linq;

public static class UserCredentialHelper
{
    public static string GenerateUsername(string fullName, HEMSDbContext context)
    {
        string baseUsername = fullName
            .Trim()
            .ToLower()
            .Replace("  ", " ")
            .Replace(" ", ".");

        string username = baseUsername;
        int counter = 1;

        while (context.Users.Any(u => u.Username == username))
        {
            username = baseUsername + counter;
            counter++;
        }

        return username;
    }

    public static string GeneratePassword(string username)
    {
        return username + "123";
    }
}
