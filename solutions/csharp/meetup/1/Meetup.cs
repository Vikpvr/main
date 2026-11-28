using System;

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
    private readonly int month;
    private readonly int year;

    public Meetup(int month, int year)
    {
        this.month = month;
        this.year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        if (schedule == Schedule.Teenth)
        {
            for (int day = 13; day <= 19; day++)
            {
                DateTime date = new DateTime(year, month, day);
                if (date.DayOfWeek == dayOfWeek)
                {
                    return date;
                }
            }
        }
        else if (schedule == Schedule.Last)
        {
            DateTime date = new DateTime(year, month, DateTime.DaysInMonth(year, month));
            while (date.DayOfWeek != dayOfWeek)
            {
                date = date.AddDays(-1);
            }
            return date;
        }
        else
        {
            int targetOccurrence = 0;
            if (schedule == Schedule.First) targetOccurrence = 1;
            else if (schedule == Schedule.Second) targetOccurrence = 2;
            else if (schedule == Schedule.Third) targetOccurrence = 3;
            else if (schedule == Schedule.Fourth) targetOccurrence = 4;

            DateTime date = new DateTime(year, month, 1);
            int count = 0;
            
            while (true)
            {
                if (date.DayOfWeek == dayOfWeek)
                {
                    count++;
                    if (count == targetOccurrence)
                    {
                        return date;
                    }
                }
                date = date.AddDays(1);
            }
        }
        
        return DateTime.MinValue;
    }
}