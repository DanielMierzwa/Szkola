using Microsoft.VisualStudio.TestTools.UnitTesting;
using IPCalculator.Core;

namespace IPCalculator.Tests.Tests;

[TestClass]
public class IPValidatorTests
{
    [TestMethod]
    [DataRow(new long[] { 0, 0, 0, 0 })]
    [DataRow(new long[] { 255, 255, 255, 255 })]
    [DataRow(new long[] { 192, 168, 1, 1 })]
    public void ValidateIPAddressSegments_ValidSegments_DoesNotThrow(
        long[] segments)
    {
        IPValidator.ValidateIPAddressSegments(
            segments, string.Join(".", segments));
    }

    [TestMethod]
    [DataRow(new long[] { 1, 2, 3 })]
    [DataRow(new long[] { 1, 2, 3, 4, 5 })]
    [DataRow(new long[] { 256, 1, 1, 1 })]
    [DataRow(new long[] { -1, 1, 1, 1 })]
    public void ValidateIPAddressSegments_InvalidSegments_ThrowsArgumentException(
        long[] segments)
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            IPValidator.ValidateIPAddressSegments(
                segments, string.Join(".", segments)));
    }

    [TestMethod]
    public void ValidateIPAddressSegments_NullSegments_ThrowsArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            IPValidator.ValidateIPAddressSegments(null!, "192.168.1.1"));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(8)]
    [DataRow(24)]
    [DataRow(31)]
    [DataRow(32)]
    public void ValidatePrefixLength_ValidPrefix_DoesNotThrow(
        int prefixLength)
    {
        IPValidator.ValidatePrefixLength(prefixLength);
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(33)]
    public void ValidatePrefixLength_PrefixOutOfRange_ThrowsArgumentOutOfRangeException(
        int prefixLength)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            IPValidator.ValidatePrefixLength(prefixLength));
    }

    [TestMethod]
    [DataRow(0L)]
    [DataRow(4294967295L)]
    [DataRow(4294967040L)]
    [DataRow(4294967294L)]
    public void ValidateSubnetMask_ValidMask_DoesNotThrow(long mask)
    {
        IPValidator.ValidateSubnetMask(mask);
    }

    [TestMethod]
    [DataRow(-1L)]
    [DataRow(4294967296L)]
    public void ValidateSubnetMask_MaskOutOfRange_ThrowsArgumentOutOfRangeException(
        long mask)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            IPValidator.ValidateSubnetMask(mask));
    }

    [TestMethod]
    [DataRow(4278255360L)] // 255.0.255.0
    [DataRow(4294967041L)] // 255.255.255.1
    [DataRow(255L)]        // 0.0.0.255
    public void ValidateSubnetMask_NonContiguousMask_ThrowsArgumentException(
        long mask)
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            IPValidator.ValidateSubnetMask(mask));
    }
}