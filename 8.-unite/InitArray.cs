using System;

class InitArray
{
    static void Main()
    {
        int[] array = new int[5];

        Console.WriteLine($"{"Index"}{"Value",8}"); 

        for (int i = 0; i < array.Length; ++i)
        {
            Console.WriteLine($"{i,5}{array[i],8}");
        }
    }
}
