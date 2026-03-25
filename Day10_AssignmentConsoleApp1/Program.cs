using System;

namespace AccessModifierDemo
{
    public class BaseClass
    {
        public int a = 10;                 // Public
        private int b = 20;                // Private
        protected int c = 30;              // Protected
        internal int d = 40;               // Internal
        protected internal int e = 50;     // Protected Internal
        private protected int f = 60;      // Private Protected

        public void ShowBase()
        {
            Console.WriteLine("Inside Base Class");
            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine(f);
        }
    }

    class DerivedClass : BaseClass
    {
        public void ShowDerived()
        {
            Console.WriteLine("Inside Derived Class");
            Console.WriteLine(a);
            // Console.WriteLine(b); // Not accessible
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine(f);
        }
    }

    class Program
    {
        static void Main()
        {
            BaseClass obj = new BaseClass();
            obj.ShowBase();

            DerivedClass d = new DerivedClass();
            d.ShowDerived();

            Console.WriteLine("Access from Main Method");
            Console.WriteLine(obj.a);
            // Console.WriteLine(obj.b); // Not accessible
            // Console.WriteLine(obj.c); // Not accessible
            Console.WriteLine(obj.d);
            Console.WriteLine(obj.e);
            // Console.WriteLine(obj.f); // Not accessible
        }
    }
}
