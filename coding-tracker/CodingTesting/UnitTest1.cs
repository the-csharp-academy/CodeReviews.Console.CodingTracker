namespace CodingTesting;
using NUnit.Framework;
using CodingTracker;
public class Tests
{
    private static readonly object[] validDates =
    {
        new TestCaseData("01-06-01", true),
        new TestCaseData("01-06-02", true),
        new TestCaseData("01-06-03", true),
        new TestCaseData("13-13-04", false),
    };

    private static readonly object[] ValidTime =
    {
        new TestCaseData("05:03", true),
        new TestCaseData("02:00", true),
        new TestCaseData("01:00", true),
        new TestCaseData("00:66", false),
    };

    [TestCaseSource(nameof(validDates))]
    public void TestValidDates(string date, bool expected)
    {
        var result = Helper.IsValidDate(date);
        Assert.AreEqual(expected, result);
    }

    [TestCaseSource(nameof(ValidTime))]
    public void TestValidTime(string duration, bool expected)
    {
        var result = Helper.IsValidDuration(duration);
        Assert.AreEqual(expected, result);
    }

}
