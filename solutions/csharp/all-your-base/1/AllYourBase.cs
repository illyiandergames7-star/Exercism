using System;
using System.Collections.Generic;
using System.Linq;

public static class AllYourBase
{
    public static int[] Rebase(int inputBase, int[] inputDigits, int outputBase)
    {
        if (inputBase < 2 || outputBase < 2 || inputDigits.Any(d => d < 0 || d >= inputBase))
        {
            throw new ArgumentException();
        }

        int value = 0;
        foreach (int digit in inputDigits)
        {
            value = value * inputBase + digit;
        }

        if (value == 0)
        {
            return new[] { 0 };
        }

        var result = new List<int>();
        while (value > 0)
        {
            result.Add(value % outputBase);
            value /= outputBase;
        }

        result.Reverse();
        return result.ToArray();
    }
}
