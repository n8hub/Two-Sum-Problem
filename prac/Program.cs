using System;
public class Solution
{
    public static void Main()
    {
        int[] ints = { 1, 2, 3, 4, 5 };
        int target = 8;

        for (int i = 0; i < ints.Length; i++) 
        {
            for (int j = i + 1; j < ints.Length; j++) 
            {
                if (ints[i] + ints[j] == target)
                {
                    Console.WriteLine($"Indices: [{i}, {j}]");
                    return;
                }
            }
        }


    }
}