using Dsa.Chapter01.Solutions;

namespace Dsa.Chapter01.Tests;

// Section 1.8 exercise solution: tests written for IsLeapYear.
public class LeapYearTests
{
    [Fact]
    public void YearDivisibleBy4IsLeap() =>
        Assert.True(Section3.IsLeapYear(2024));

    [Fact]
    public void YearDivisibleBy100IsNotLeap() =>
        Assert.False(Section3.IsLeapYear(1900));

    [Fact]
    public void YearDivisibleBy400IsLeap() =>
        Assert.True(Section3.IsLeapYear(2000));

    [Theory]
    [InlineData(2023)]
    [InlineData(2025)]
    [InlineData(2026)]
    public void OrdinaryYearsAreNotLeap(int year) =>
        Assert.False(Section3.IsLeapYear(year));
}
