using System.Globalization;
using System.Numerics;

class Program
{
    /* struct Person
     {
         public string name;
         public int age;

         public Person(string name, int age)
         {
             this.name = name;
             this.age = age;
         }
     } */
    class Person
    {
        public string name;
        public int age;
        public Person()
        {
            this.name = "";
            this.age = 0;
        }
        public Person(string name)
        {
            this.name = name;
            this.age = 0;
        }
        public Person(int age)
        {
            this.name = " ";
            this.age = age;
        }
        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public string ReturnDetails()
        {
            return $"Name : {name} Age : {age}";
        }
    }
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter your name:");
        string? name = Console.ReadLine();
        Console.WriteLine("Enter your age:");
        int age = Convert.ToInt32(Console.ReadLine());
        Person person = new Person(name, age);
        if (!string.IsNullOrEmpty(person.name) && person.age > -1)
        {
            Console.WriteLine(person.ReturnDetails());
        }

    }

}