using kollyaz.CodingTracker.Models;
using kollyaz.CodingTracker.Helpers;

namespace CodingTracker.Tests;

public class DateTimeHelperTests
{
  [Fact]
  public void Duration_ShouldReturnCorrectDuration()
  {
    var startTime = new DateTime(2026, 12, 2, 9, 0, 0);
    var endTime = new DateTime(2026, 12, 2, 11, 0, 0);

    var session = new CodingSession(startTime, endTime);

    var result = session.Duration;

    Assert.Equal(TimeSpan.FromHours(2), result);
  }

  [Theory]
  [InlineData(11, 9)]
  [InlineData(10, 10)]
  [InlineData(15, 12)]
  public void Constructor_ShouldRejectInvalidTimeRange(int start, int end)
  {
    var startTime = new DateTime(2026, 12, 2, start, 0, 0);
    var endTime = new DateTime(2026, 12, 2, end, 0, 0);

    Assert.Throws<ArgumentException>(() =>
    {
      new CodingSession(startTime, endTime);
    });
  }

  [Fact]
  public void ParseFromDatabase_ShouldPreserveSeconds()
  {
    string value = "07/12/2026 10:00:37";

    DateTime result = DateTimeHelper.ParseFromDatabase(value);

    Assert.Equal(37, result.Second);
  }
}