using System;
using System.Collections.Generic;
using System.Text;

namespace IPCalculator.Core;

public static class IPValidator
{
    public static void ValidateIPAddressSegments(
        long[] segments,
        string ipAddress)
    {
        ArgumentNullException.ThrowIfNull(segments);

        if (segments.Length != 4)
        {
            throw new ArgumentException(
                $"Invalid IP address format: {ipAddress}");
        }

        foreach (long segment in segments)
        {
            if(segment<0L || segment>255L)
            {
                throw new ArgumentException(
                $"Invalid IP address segment value: {ipAddress}");
            }
        }
    }

    public static void ValidatePrefixLength(int prefixLength)
    {
        if (prefixLength < 0 || prefixLength > 32)
        {
            throw new ArgumentOutOfRangeException(
                nameof(prefixLength),
                "Prefix length must be between 0 and 32.");
        }
    }

    public static void ValidateSubnetMask(long subnetMask)
    {
        if (subnetMask < 0 || subnetMask > uint.MaxValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(subnetMask),
                "Subnet mask must be a valid 32-bit unsigned integer.");
        }

        long hostBits = (~subnetMask) & uint.MaxValue;

        if ((hostBits & (hostBits + 1)) != 0)
        {
            throw new ArgumentException(
                "Subnet mask must consist of contiguous leading ones.",
                nameof(subnetMask));
        }
    }
}