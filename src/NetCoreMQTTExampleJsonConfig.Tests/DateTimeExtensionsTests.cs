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
    ///     Checks that the offset of the local time zone is returned. The offset used to be hard coded to one or two
    ///     hours, which is only correct for Central Europe and silently wrong everywhere else.
    /// </summary>
    [TestMethod]
    public void GetTimeZoneOffsetReturnsTheOffsetOfTheLocalTimeZone()
    {
        var winterDate = new DateTime(2026, 1, 15, 12, 0, 0);
        var summerDate = new DateTime(2026, 7, 15, 12, 0, 0);

        Assert.AreEqual(TimeZoneInfo.Local.GetUtcOffset(winterDate), winterDate.GetTimeZoneOffset());
        Assert.AreEqual(TimeZoneInfo.Local.GetUtcOffset(summerDate), summerDate.GetTimeZoneOffset());
    }

    /// <summary>
    ///     Checks that the end of the month carries the offset of the local time zone for that date.
    /// </summary>
    [TestMethod]
    public void EndOfCurrentMonthUsesTheLocalTimeZoneOffset()
    {
        var date = new DateTimeOffset(new DateTime(2026, 8, 14, 12, 0, 0), TimeSpan.FromHours(2));
        var expectedOffset = TimeZoneInfo.Local.GetUtcOffset(new DateTime(2026, 8, 31, 23, 59, 59));

        var result = date.EndOfCurrentMonth();

        Assert.AreEqual(expectedOffset, result.Offset);
    }
}
