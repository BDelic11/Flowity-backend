namespace Flowity.Domain.Common;

public record TimeRange
{
    private TimeRange()
    {
    }
    public DateTimeOffset Start { get; init; }
    public DateTimeOffset End { get; init; }
    
    public int DurationInMinutes => End.Subtract(Start).Minutes;

    public static TimeRange Create(DateTimeOffset start, DateTimeOffset end)
    {
        if (start > end)
        {
            throw new ApplicationException("Start must be before end");
        }
        
        return new TimeRange() { Start = start, End = end };
    }
};