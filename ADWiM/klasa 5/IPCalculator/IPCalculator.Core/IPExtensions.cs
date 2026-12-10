using System.Globalization;

namespace IPCalculator.Core;

public static class IPExtensions
{
    public static long ToIPNumber(this string ipAddress)
    {

        ArgumentNullException.ThrowIfNull(ipAddress);

        string[] parts = ipAddress.Split('.');

        try
        {
            long[] segments = parts
            .Select(part => long.Parse(
                part,
                NumberStyles.None,
                CultureInfo.InvariantCulture))
            .ToArray();
            IPValidator.ValidateIPAddressSegments(segments, ipAddress);

            return (segments[0] << 24)
                 | (segments[1] << 16)
                 | (segments[2] << 8)
                 | segments[3];
        }
        catch
        {
            throw new ArgumentException("IP adress is incorrect format");
        }
        
    }

    public static string ToIPAddress(this long ipNumber)
    {
        if (ipNumber < 0 || ipNumber > uint.MaxValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ipNumber),
                "IP number must be between 0 and UInt32.MaxValue.");
        }

        long a = (ipNumber >> 24) & 255;
        long b = (ipNumber >> 16) & 255;
        long c = (ipNumber >> 8) & 255;
        long d = ipNumber & 255;

        return $"{a}.{b}.{c}.{d}";
    }

    public static long GetSubnetMask(this int prefixLength)
    {
        IPValidator.ValidatePrefixLength(prefixLength);

        if (prefixLength == 0)
        {
            return 0L;
        }

        return (uint.MaxValue << (32 - prefixLength)) & uint.MaxValue;
    }

    public static int GetPrefixLengthFromSubnetMask(
        this long subnetMask)
    {
        IPValidator.ValidateSubnetMask(subnetMask);

        int prefixLength = 0;

        for (int i = 31; i >= 0; i--)
        {
            if ((subnetMask & (1L << i)) != 0)
            {
                prefixLength++;
            }
            else
            {
                break;
            }
        }

        return prefixLength;
    }

    public static long Pow(this int baseValue, int exponent)
    {
        if (exponent < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(exponent),
                "Exponent cannot be negative.");
        }

        long result = 1;

        checked
        {
            for (int i = 0; i < exponent; i++)
            {
                result *= baseValue;
            }
        }

        return result;
    }
}