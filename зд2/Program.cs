using System;
using System.Collections.Generic;
public delegate bool NumberCheck(int number);
public class Program
{
    public static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        Console.WriteLine("Четные числа:");
        FilterNumbers(numbers, IsEven);
        Console.WriteLine("\nНечетные числа:");
        FilterNumbers(numbers, IsOdd);
    }
    public static void FilterNumbers(int[] numbers, NumberCheck check)
    {
        foreach (int n in numbers)
        {
            if (check(n))
            {
                Console.Write(n + " ");
            }
        }
        Console.WriteLine();
    }
    public static bool IsEven(int n) => n % 2 == 0;
    public static bool IsOdd(int n) => n % 2 != 0;
}
