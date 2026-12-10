namespace IPCalculator.Core;

public static class AddressCalculator
{
    public static long GetSubnetMask(int prefixLength)
    {
        return prefixLength.GetSubnetMask();
    }

    public static int GetPrefixLengthFromSubnetMask(long subnetMask)
    {
        return subnetMask.GetPrefixLengthFromSubnetMask();
    }

    public static long CalculateSubnetAddress(
        long ipAddress,
        long subnetMask)
    {
        ValidateIPAddressNumber(ipAddress);
        IPValidator.ValidateSubnetMask(subnetMask);

        return ipAddress & subnetMask;
    }

    public static long CalculateBroadcastAddress(
        long ipAddress,
        long subnetMask)
    {
        ValidateIPAddressNumber(ipAddress);
        IPValidator.ValidateSubnetMask(subnetMask);

        return (ipAddress | (~subnetMask & uint.MaxValue))
               & uint.MaxValue;
    }

    private static void ValidateIPAddressNumber(long ipAddress)
    {
        if (ipAddress < 0 || ipAddress > uint.MaxValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ipAddress),
                "IP number must be between 0 and UInt32.MaxValue.");
        }
    }
}