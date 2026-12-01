using System.Security.Cryptography;
using System.Text;

namespace url_shortener.Services;

public static class UniqueIdGenerator
{
    public static byte[] GenerateUrlId()
    {
        return RandomNumberGenerator.GetBytes(6);
    }
}
