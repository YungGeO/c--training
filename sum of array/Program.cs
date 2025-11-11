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
        public string Name { get; set; }
        public int Age { get; set; }
        /* public string Name { get => name; set => name = value; }
         public int Age { get => age; set => age = value; }*/
        /* public string Name
         {
             get
             {
                 return name;
             }
             set
             {
                 name = !string.IsNullOrEmpty(value) ? value : "Invalid input";
             }
         }
         public int Age
         {
             get
             {
                 return age;
             }
             set
             {
                 age = value >= 0 && value <= 150 ? value : -1;
             }
         }*/

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string ReturnDetails()
        {
            return $"Name : {Name} Age : {Age}";
        }
    }
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter your name:");
        string? name = Console.ReadLine();
        Console.WriteLine("Enter your age:");
        int age = Convert.ToInt32(Console.ReadLine());
        Person person = new Person(name, age);

        Console.WriteLine(person.ReturnDetails());


    }

}