using System.Security.Principal;
using System.Transactions;

class Program
{
    static void Main(string[] args)
    {
        List<int> even = new List<int>();
        List<int> odd = new List<int>();
        int number;
        Console.WriteLine("give me the numbers you want to find out how many are odd or even");

        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine($"please enter a valid integer your input is not a valid option");
        }
        ;

        for (int i = 0; i < number; i++)
        {
            if (i % 2 == 0)
            {
                even.Add(i);
            }
            else
            {
                odd.Add(i);
            }
        }
        foreach (var num in even)
        {
            Console.Write($"{num} ");
        }
        Console.WriteLine();
        for (int i = 0; i < odd.Count; i++)
        {
            Console.Write($"{odd[i]} ");
        }
    }
}