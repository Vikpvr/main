using System;
using System.Collections.Generic;
using System.Linq;

public static class VariableLengthQuantity
{
    public static uint[] Encode(uint[] numbers)
    {
        var result = new List<uint>();

        foreach (uint number in numbers)
        {
            if (number == 0)
            {
                result.Add(0);
                continue;
            }

            var bytes = new List<uint>();
            uint value = number;

            while (value > 0)
            {
                bytes.Add(value & 0x7F);
                value >>= 7;
            }

            bytes.Reverse();

            for (int i = 0; i < bytes.Count - 1; i++)
            {
                bytes[i] |= 0x80;
            }

            result.AddRange(bytes);
        }

        return result.ToArray();
    }

    public static uint[] Decode(uint[] bytes)
    {
        var result = new List<uint>();
        uint currentValue = 0;
        bool hasStarted = false;

        foreach (uint b in bytes)
        {
            bool isContinuation = (b & 0x80) != 0;
            
            currentValue = (currentValue << 7) | (b & 0x7F);
            hasStarted = true;

            if (!isContinuation)
            {
                result.Add(currentValue);
                currentValue = 0;
                hasStarted = false;
            }
        }

        if (hasStarted)
        {
            throw new InvalidOperationException("Incomplete byte sequence");
        }

        return result.ToArray();
    }
}