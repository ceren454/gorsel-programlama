using System;

class SumArray
{
    static void Main()
    {
        int[] array = { 87, 68, 94, 100, 83, 78, 85, 91, 76, 87 };
        int total = 0;

        for (int i = 0; i < array.Length; ++i)
        {
            total += array[i];
        }

        Console.WriteLine($"Total of array elements: {total}");
    }
}
