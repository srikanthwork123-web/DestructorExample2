using System;

namespace DestructorExample
{
    class Class1
    {
        // Normal constructor
        public Class1()
        {
            Console.WriteLine("Constructor");
            //Ex: opening the db connection
        }
        //Normal Method
        public void sample()
        {
            Console.WriteLine("i am sample");
        }
        //destructor
        ~Class1()//it is similar to constructor sysntax just we add ~ tild symbol.
        {
            Console.WriteLine("Destructor");
            //Ex: closing the db connection
        }
    }
    class Program
    {
        static void Main()
        {
            //whenerver you create object for the class, constructor will be called automatically.
            Class1 c1 = new Class1(); //constructor will be called here
            //lot of code
            //db work is over
            c1.sample();//Here calling the methods...
            Console.ReadKey();
        } //destructor will be called here
    }
}


