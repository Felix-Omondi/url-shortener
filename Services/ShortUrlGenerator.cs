using System;
using System.Numerics;
using System.Text;

namespace url_shortener.Services;

public static class ShortUrlGenerator
{
    private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

    public static string GenerateShortUrl(byte[] urlId)
    {
        int leadingZeros = 0;
        while (leadingZeros < urlId.Length && urlId[leadingZeros] == 0)
        {
            leadingZeros++;
        }

        var value = new BigInteger(urlId, isUnsigned: true, isBigEndian: true);
        System.Console.WriteLine($"BIG INT VALUE: {value}");
        var sb = new StringBuilder();
        while (value > 0)
        {
            value = BigInteger.DivRem(value, 62, out BigInteger remainder);
            sb.Insert(0, Alphabet[(int)remainder]);
        }

        return new string('0', leadingZeros) + sb.ToString();
    }
}
