using Microsoft.VisualStudio.TestTools.UnitTesting;
using IPCalculator.Core;

namespace IPCalculator.Tests.Tests;

[TestClass]
public class IPExtensionsTests
{
    [TestMethod]
    [DataRow(0L, "0.0.0.0")]
    [DataRow(3232235777L, "192.168.1.1")]
    [DataRow(4294967295L, "255.255.255.255")]
    public void ToIPAddress_ValidNumber_ReturnsDottedNotation(
        long number, string expected)
    {
        Assert.AreEqual(expected, number.ToIPAddress());
    }

    [TestMethod]
    [DataRow(-1L)]
    [DataRow(4294967296L)]
    public void ToIPAddress_NumberOutOfRange_ThrowsArgumentOutOfRangeException(
        long number)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            number.ToIPAddress());
    }

    [TestMethod]
    [DataRow("255.255.255.255", 4294967295L)]
    [DataRow("192.168.1.1", 3232235777L)]
    [DataRow("0.0.0.0", 0L)]
    public void ToIPNumber_ValidAddress_ReturnsNumber(
        string address, long expected)
    {
        Assert.AreEqual(expected, address.ToIPNumber());
    }

    [TestMethod]
    [DataRow("1.2.3")]
    [DataRow("1.2.3.4.5")]
    [DataRow("256.1.1.1")]
    [DataRow("-1.1.1.1")]
    public void ToIPNumber_InvalidAddress_ThrowsArgumentException(
        string address)
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            address.ToIPNumber());
    }

    [TestMethod]
    public void ToIPNumber_NullAddress_ThrowsArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            IPExtensions.ToIPNumber(null!));
    }

    [TestMethod]
    public void ToIPNumber_ThenToIPAddress_ReturnsOriginalAddress()
    {
        string address = "172.16.254.1";

        string actual = address.ToIPNumber().ToIPAddress();

        Assert.AreEqual(address, actual);
    }

    [TestMethod]
    [DataRow(0, "0.0.0.0")]
    [DataRow(7, "254.0.0.0")]
    [DataRow(8, "255.0.0.0")]
    [DataRow(9, "255.128.0.0")]
    [DataRow(24, "255.255.255.0")]
    [DataRow(26, "255.255.255.192")]
    [DataRow(31, "255.255.255.254")]
    [DataRow(32, "255.255.255.255")]
    public void GetSubnetMask_ValidPrefix_ReturnsCorrectMask(
        int prefix, string expected)
    {
        Assert.AreEqual(expected, prefix.GetSubnetMask().ToIPAddress());
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(33)]
    public void GetSubnetMask_PrefixOutOfRange_ThrowsArgumentOutOfRangeException(
        int prefix)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            prefix.GetSubnetMask());
    }

    [TestMethod]
    [DataRow("0.0.0.0", 0)]
    [DataRow("255.0.0.0", 8)]
    [DataRow("255.128.0.0", 9)]
    [DataRow("255.255.255.0", 24)]
    [DataRow("255.255.255.254", 31)]
    [DataRow("255.255.255.255", 32)]
    public void GetPrefixLengthFromSubnetMask_ValidMask_ReturnsCorrectPrefix(
        string mask, int expected)
    {
        long maskNumber = mask.ToIPNumber();

        Assert.AreEqual(expected, maskNumber.GetPrefixLengthFromSubnetMask());
    }

    [TestMethod]
    public void GetPrefixLengthFromSubnetMask_NonContiguousMask_ThrowsArgumentException()
    {
        long mask = "255.0.255.0".ToIPNumber();

        Assert.ThrowsExactly<ArgumentException>(() =>
            mask.GetPrefixLengthFromSubnetMask());
    }

    [TestMethod]
    [DataRow(2, 0, 1L)]
    [DataRow(2, 10, 1024L)]
    [DataRow(3, 4, 81L)]
    [DataRow(10, 1, 10L)]
    public void Pow_ValidInput_ReturnsCorrectResult(
        int baseValue, int exponent, long expected)
    {
        Assert.AreEqual(expected, baseValue.Pow(exponent));
    }

    [TestMethod]
    public void Pow_ZeroExponent_ReturnsOne()
    {
        Assert.AreEqual(1L, 42.Pow(0));
    }

    [TestMethod]
    public void Pow_NegativeExponent_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            2.Pow(-1));
    }

    [TestMethod]
    public void Pow_Overflow_ThrowsOverflowException()
    {
        Assert.ThrowsExactly<OverflowException>(() =>
            2.Pow(63));
    }
}