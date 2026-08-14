// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DateTimeExtensionsTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A test class to test the <see cref="DateTimeExtensions" /> and the <see cref="DateTimeOffsetExtensions" />.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace NetCoreMQTTExampleJsonConfig.Tests;

/// <summary>
///     A test class to test the <see cref="DateTimeExtensions" /> and the <see cref="DateTimeOffsetExtensions" />.
/// </summary>
[TestClass]
public class DateTimeExtensionsTests
{
    /// <summary>
    ///     Checks that the end of the current month is the last day of that month.
    /// </summary>
    [TestMethod]
    public void EndOfCurrentMonthReturnsTheLastDayOfTheMonth()
    {
        var date = new DateTimeOffset(new DateTime(2026, 8, 14, 12, 0, 0), TimeSpan.FromHours(2));
        var result = date.EndOfCurrentMonth();

        Assert.AreEqual(2026, result.Year);
        Assert.AreEqual(8, result.Month);
        Assert.AreEqual(31, result.Day);
    }

    /// <summary>
    ///     Checks that the end of the current month is the last second of that day.
    /// </summary>
    [TestMethod]
    public void EndOfCurrentMonthReturnsTheLastSecondOfTheDay()
    {
        var date = new DateTimeOffset(new DateTime(2026, 8, 14, 12, 0, 0), TimeSpan.FromHours(2));
        var result = date.EndOfCurrentMonth();

        Assert.AreEqual(23, result.Hour);
        Assert.AreEqual(59, result.Minute);
        Assert.AreEqual(59, result.Second);
    }

    /// <summary>
    ///     Checks that February of a leap year ends on the 29th.
    /// </summary>
    [TestMethod]
    public void EndOfCurrentMonthHandlesALeapYear()
    {
        var date = new DateTimeOffset(new DateTime(2024, 2, 1, 0, 0, 0), TimeSpan.FromHours(1));
        var result = date.EndOfCurrentMonth();

        Assert.AreEqual(29, result.Day);
    }

    /// <summary>
    ///     Checks that February of a normal year ends on the 28th.
    /// </summary>
    [TestMethod]
    public void EndOfCurrentMonthHandlesANonLeapYear()
    {
        var date = new DateTimeOffset(new DateTime(2026, 2, 1, 0, 0, 0), TimeSpan.FromHours(1));
        var result = date.EndOfCurrentMonth();

        Assert.AreEqual(28, result.Day);
    }

    /// <summary>
    ///     Checks that the time zone offset is one of the two Central European offsets. The offsets are hard coded in
    ///     <see cref="DateTimeExtensions.GetTimeZoneOffset"/>, so this holds no matter which time zone the machine is in.
    /// </summary>
    [TestMethod]
    public void GetTimeZoneOffsetReturnsACentralEuropeanOffset()
    {
        var winter = new DateTime(2026, 1, 15, 12, 0, 0).GetTimeZoneOffset();
        var summer = new DateTime(2026, 7, 15, 12, 0, 0).GetTimeZoneOffset();

        CollectionAssert.Contains(new[] { TimeSpan.FromHours(1), TimeSpan.FromHours(2) }, winter);
        CollectionAssert.Contains(new[] { TimeSpan.FromHours(1), TimeSpan.FromHours(2) }, summer);
    }
}
