using System.Globalization;
using System.Numerics;

class Program
{
    public static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Enter number");
            int num = Convert.ToInt32(Console.ReadLine());
        }
        catch (FormatException)
        {
            Console.WriteLine("Error:Wrong Format !");
        }
        catch (Exception)
        {
            Console.WriteLine("SOMETHING WENT WRONG OMG.!");
        }



    }

}