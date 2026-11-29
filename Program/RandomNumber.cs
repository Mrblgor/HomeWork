using System;

namespace Program;

internal class RandomNumber : INumberGenerator
{
    public int GetNumber(int start, int end)
    {
        if (start > end)
            throw new ArgumentException("Левая граница не может быть больше правой.");

        int upperBound = end == int.MaxValue ? int.MaxValue : end + 1;
        return Random.Shared.Next(start, upperBound);
    }
}