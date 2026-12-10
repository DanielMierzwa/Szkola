using Microsoft.VisualStudio.TestTools.UnitTesting;
using IPCalculator.Core;

namespace IPCalculator.Tests.Tests;

[TestClass]
public class AddressCalculatorTests
{
    [TestMethod]
    public void GetPrefixLengthFromSubnetMask_AllPrefixes_RoundTripsWithGetSubnetMask()
    {
        for (int prefixLength = 0; prefixLength <= 32; prefixLength++)
        {
            long mask = AddressCalculator.GetSubnetMask(prefixLength);

            Assert.AreEqual(
                prefixLength,
                AddressCalculator.GetPrefixLengthFromSubnetMask(mask),
                $"Prefix /{prefixLength}");
        }
    }

    [TestMethod]
    [DataRow(3232235786L, 24, 3232235776L)]
    [DataRow(3232238157L, 26, 3232238144L)]
    [DataRow(0L, 0, 0L)]
    [DataRow(4294967295L, 32, 4294967295L)]
    public void CalculateSubnetAddress_ValidInput_ReturnsNetworkAddress(
        long ip, int prefix, long expected)
    {
        long mask = AddressCalculator.GetSubnetMask(prefix);

        Assert.AreEqual(
            expected,
            AddressCalculator.CalculateSubnetAddress(ip, mask));
    }

    [TestMethod]
    [DataRow(3232235786L, 24, 3232236031L)]
    [DataRow(3232238157L, 26, 3232238207L)]
    [DataRow(0L, 0, 4294967295L)]
    [DataRow(4294967295L, 32, 4294967295L)]
    public void CalculateBroadcastAddress_ValidInput_ReturnsBroadcastAddress(
        long ip, int prefix, long expected)
    {
        long mask = AddressCalculator.GetSubnetMask(prefix);

        Assert.AreEqual(
            expected,
            AddressCalculator.CalculateBroadcastAddress(ip, mask));
    }

    [TestMethod]
    public void CalculateBroadcastAddress_AllPrefixes_ResultFitsIn32Bits()
    {
        long ip = 3232235786L;

        for (int prefix = 0; prefix <= 32; prefix++)
        {
            long mask = AddressCalculator.GetSubnetMask(prefix);

            long actual = AddressCalculator.CalculateBroadcastAddress(
                ip, mask);

            Assert.IsTrue(
                actual >= 0 && actual <= uint.MaxValue,
                $"Broadcast poza zakresem IPv4 dla /{prefix}: {actual}");
        }
    }

    [TestMethod]
    public void CalculateSubnetAddress_InvalidIp_ThrowsArgumentOutOfRangeException()
    {
        long mask = AddressCalculator.GetSubnetMask(24);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            AddressCalculator.CalculateSubnetAddress(-1, mask));
    }

    [TestMethod]
    public void CalculateBroadcastAddress_InvalidIp_ThrowsArgumentOutOfRangeException()
    {
        long mask = AddressCalculator.GetSubnetMask(24);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            AddressCalculator.CalculateBroadcastAddress(
                4294967296L, mask));
    }

    [TestMethod]
    public void CalculateSubnetAddress_InvalidMask_ThrowsArgumentException()
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            AddressCalculator.CalculateSubnetAddress(
                3232235786L, 4278255360L));
    }

    [TestMethod]
    public void CalculateBroadcastAddress_InvalidMask_ThrowsArgumentException()
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            AddressCalculator.CalculateBroadcastAddress(
                3232235786L, 4294967041L));
    }

    [TestMethod]
    public void CalculateSubnetAddress_PrefixZero_ReturnsZero()
    {
        long ip = "192.168.1.10".ToIPNumber();
        long mask = AddressCalculator.GetSubnetMask(0);

        Assert.AreEqual(
            "0.0.0.0",
            AddressCalculator.CalculateSubnetAddress(ip, mask).ToIPAddress());
    }

    [TestMethod]
    public void CalculateBroadcastAddress_PrefixZero_ReturnsMaximumIPv4Address()
    {
        long ip = "192.168.1.10".ToIPNumber();
        long mask = AddressCalculator.GetSubnetMask(0);

        Assert.AreEqual(
            "255.255.255.255",
            AddressCalculator.CalculateBroadcastAddress(ip, mask).ToIPAddress());
    }

    [TestMethod]
    public void CalculateSubnetAddress_PrefixThirtyTwo_ReturnsSameAddress()
    {
        long ip = "203.0.113.42".ToIPNumber();
        long mask = AddressCalculator.GetSubnetMask(32);

        Assert.AreEqual(
            ip,
            AddressCalculator.CalculateSubnetAddress(ip, mask));
    }

    [TestMethod]
    public void CalculateBroadcastAddress_PrefixThirtyTwo_ReturnsSameAddress()
    {
        long ip = "203.0.113.42".ToIPNumber();
        long mask = AddressCalculator.GetSubnetMask(32);

        Assert.AreEqual(
            ip,
            AddressCalculator.CalculateBroadcastAddress(ip, mask));
    }

    [TestMethod]
    public void GetSubnetMask_InvalidPrefix_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            AddressCalculator.GetSubnetMask(33));
    }
}