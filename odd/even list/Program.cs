using System.Security.Principal;

class Program
{
    static void Main(string[] args)
    {
        List<int> even = new List<int>();
        List<int> odd = new List<int>();

        for (int i = 0; i < 20; i++)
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