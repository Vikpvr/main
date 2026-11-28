using System;

public class Clock : IEquatable<Clock>
{
    private readonly int totalMinutes;

    public Clock(int hours, int minutes)
    {
        int total = (hours * 60 + minutes) % 1440;
        if (total < 0)
        {
            total += 1440;
        }
        totalMinutes = total;
    }

    public Clock Add(int minutesToAdd)
    {
        return new Clock(0, totalMinutes + minutesToAdd);
    }

    public Clock Subtract(int minutesToSubtract)
    {
        return new Clock(0, totalMinutes - minutesToSubtract);
    }

    public override string ToString()
    {
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;
        return $"{hours:D2}:{minutes:D2}";
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Clock);
    }

    public bool Equals(Clock other)
    {
        if (other == null)
        {
            return false;
        }
        return totalMinutes == other.totalMinutes;
    }

    public override int GetHashCode()
    {
        return totalMinutes.GetHashCode();
    }
}