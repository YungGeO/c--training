using System.Security.Principal;
using System.Transactions;

class Program
{
    static void Main(string[] args)
    {
        int num;
        int length;

        Console.WriteLine("Give me the number you want to be multiplied");
        while (!int.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Give me a valid integer for the number you want to multiply");
        }
        Console.WriteLine("Give me the length  you want the array to be");
        while (!int.TryParse(Console.ReadLine(), out length))
        {
            Console.WriteLine("Give me a valid integer for the length you want ");
        }

        int[] result = new int[length];


        for (int i = 1; i <= length; i++)
        {
            result[i - 1] = num * i;
        }
        foreach (var number in result)
        {
            Console.Write($"{number} ");
        }
    }
}