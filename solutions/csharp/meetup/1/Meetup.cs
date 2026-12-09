using System;
using System.Collections.Generic;
using System.Linq;

public enum Schedule
{
    Teenth,
    First,
    Second,
    Third,
    Fourth,
    Last
}

public class Meetup
{
    private readonly int _month;
    private readonly int _year;

    public Meetup(int month, int year)
    {
        _month = month;
        _year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        int daysInMonth = DateTime.DaysInMonth(_year, _month);
        IEnumerable<DateTime> matchingDays = Enumerable.Range(1, daysInMonth)
            .Select(day => new DateTime(_year, _month, day))
            .Where(date => date.DayOfWeek == dayOfWeek);

        return schedule switch
        {
            Schedule.Teenth => matchingDays.First(d => d.Day >= 13 && d.Day <= 19),
            Schedule.First => matchingDays.ElementAt(0),
            Schedule.Second => matchingDays.ElementAt(1),
            Schedule.Third => matchingDays.ElementAt(2),
            Schedule.Fourth => matchingDays.ElementAt(3),
            Schedule.Last => matchingDays.Last(),
            _ => throw new ArgumentOutOfRangeException(nameof(schedule))
        };
    }
}
