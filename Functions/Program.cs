class Program
{
    public static void Greet(string name)
    {
        Console.WriteLine($"Welcome {name} to my program");
    }
    public static void Main(string[] args)
    {
        Console.WriteLine("Hello,Give me your name");
        string? name = Console.ReadLine();
        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("please enter your name again");
        }
        else { Greet(name); }

    }
}