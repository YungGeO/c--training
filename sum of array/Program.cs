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
        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
    }
    public static void Main(string[] args)
    {
        Person person = new Person("George", 23);
        Console.WriteLine($"{person.name}, {person.age}");
    }

}