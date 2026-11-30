using System.Data;
using Dapper;

namespace CodingTracker.Handlers;

public class StringToTimeSpanHandler : SqlMapper.TypeHandler<TimeSpan>
{
    public override TimeSpan Parse(object value)
    {
        return TimeSpan.Parse((string)value);
    }

    public override void SetValue(
        IDbDataParameter parameter,
        TimeSpan value)
    {
        parameter.Value = value.ToString();
    }
}