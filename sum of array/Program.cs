using System.Globalization;
using System.Numerics;

class Program
{
    public static void Main(string[] args)
    {
        int[] numbers = new int[] { 0, 2, 3, 4, 1, 5, 6 };
        Console.WriteLine();
        Console.WriteLine(SumOfNumbers(numbers));
        foreach (var item in numbers)
        {
            Console.Write($"{item} ");
        }

        Array.Sort(numbers);
        foreach (var item in numbers)
        {
            Console.Write($"{item} ");
        }
    }
    static int SumOfNumbers(int[] numbers)
    {
        int total = 0;
        foreach (var num in numbers)
        {
            total += num;
        }
        return total;
    }
}