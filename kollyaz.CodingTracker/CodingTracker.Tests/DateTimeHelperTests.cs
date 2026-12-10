using kollyaz.CodingTracker.Models;
using kollyaz.CodingTracker.Helpers;
using kollyaz.CodingTracker.Testing;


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
  public void Update_ShouldChangeStartAndEndTimes()
  {
    var session = new CodingSession(
        new DateTime(2026, 12, 2, 9, 0, 0),
        new DateTime(2026, 12, 2, 11, 0, 0)
    );

    var newStartTime = new DateTime(2026, 12, 2, 13, 0, 0);
    var newEndTime = new DateTime(2026, 12, 2, 15, 0, 0);

    session.Update(newStartTime, newEndTime);

    Assert.Equal(newStartTime, session.StartTime);
    Assert.Equal(newEndTime, session.EndTime);
  }

  [Theory]
  [InlineData(11, 9)]
  [InlineData(10, 10)]
  [InlineData(15, 12)]
  public void Update_ShouldRejectInvalidTimeRange(int start, int end)
  {
    var session = new CodingSession(
       new DateTime(2026, 12, 2, 9, 0, 0),
       new DateTime(2026, 12, 2, 11, 0, 0)
   );

    var newStartTime = new DateTime(2026, 12, 2, start, 0, 0);
    var newEndTime = new DateTime(2026, 12, 2, end, 0, 0);

    Assert.Throws<ArgumentException>(() =>
    {
      session.Update(newStartTime, newEndTime);
    });
  }

  [Fact]
  public void Update_ShouldPreserveOriginalTimes_WhenUpdateIsInvalid()
  {
    var originalStart = new DateTime(2026, 12, 2, 9, 0, 0);
    var originalEnd = new DateTime(2026, 12, 2, 11, 0, 0);

    var session = new CodingSession(originalStart, originalEnd);

    var invalidStart = new DateTime(2026, 12, 2, 12, 0, 0);
    var invalidEnd = new DateTime(2026, 12, 2, 10, 0, 0);

    Assert.Throws<ArgumentException>(() =>
        session.Update(invalidStart, invalidEnd));

    Assert.Equal(originalStart, session.StartTime);
    Assert.Equal(originalEnd, session.EndTime);
  }

  [Fact]
  public void ParseFromDatabase_ShouldPreserveSeconds()
  {
    string value = "07/12/2026 10:00:37";

    DateTime result = DateTimeHelper.ParseFromDatabase(value);

    Assert.Equal(37, result.Second);
  }
}