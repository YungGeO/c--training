using System.Globalization;
using System.Numerics;

class Program
{
    public static void Main(string[] args)
    {
        int[] numbers = new int[] { 0, 2, 3, 4, 1, 5, 6 };
        if (SumOfNumbers(numbers, out int total))
        {
            foreach (var item in numbers)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine($"Total:{total}");
        }
        else
        {
            Console.WriteLine("the array is empty");
        }


        Array.Sort(numbers);
        foreach (var item in numbers)
        {
            Console.Write($"{item} ");
        }
    }
    static bool SumOfNumbers(int[] numbers, out int total)
    {
        total = 0;
        if (numbers.Length > 0)
        {
            foreach (var num in numbers)
            {
                total += num;
            }
            return true;
        }
        return false;

    }
}