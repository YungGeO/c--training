using System.Globalization;
using System.Numerics;

class Program
{
    public static void Main(string[] args)
    {
        bool looping = true;
        while (looping)
        {
            try
            {
                Console.WriteLine("Enter number");
                int num = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(num);
                looping = false;
            }

            catch (Exception e)
            {

                Console.WriteLine($"error:{e.Message}");
            }

        }



    }

}