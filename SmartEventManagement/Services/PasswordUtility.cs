using System.Security.Cryptography;
using System.Text;

namespace SmartEventManagement.Services;

public static class PasswordUtility
{
    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
