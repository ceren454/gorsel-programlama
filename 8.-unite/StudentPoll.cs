using System;

class StudentPoll
{
    static void Main()
    {

        int[] responses = { 1, 2, 5, 4, 3, 5, 2, 1, 3, 3, 1, 4, 3, 3, 3,
                            2, 3, 3, 2, 14 };
        int[] frequency = new int[6]; 

        for (int i = 0; i < responses.Length; ++i)
        {
            try
            {
                ++frequency[responses[i]];
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine($"   responses[{i}] = {responses[i]}\n");
            }
        }

        Console.WriteLine($"{"Rating"}{"Frequency",10}");

        for (int rating = 1; rating < frequency.Length; ++rating)
        {
            Console.WriteLine($"{rating,6}{frequency[rating],10}");
        }
    }
}
