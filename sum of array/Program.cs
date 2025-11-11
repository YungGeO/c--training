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
    }
    public static void Main(string[] args)
    {
        Person person = new Person("George", 23);
        Console.WriteLine($"{person.name}, {person.age}");
    }

}