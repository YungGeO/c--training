class Program
{
    public static string Name()
    {
        Console.WriteLine("Hello,Give me your name");
        while (true)
        {
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("please enter your name again");
            }
            else
            {
                return name;
            }
        }


    }
    public static void Greet(string name)
    {
        Console.WriteLine($"Welcome {name} to my program");
    }
    public static void Main(string[] args)
    {
        string name = Name();
        Greet(name);

    }
}