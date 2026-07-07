using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question16
{
    internal class Program
    {
        class Rectangle { public virtual double Area() => 0; }
        class Square : Rectangle
        {
            public override double Area() => throw new NotImplementedException();
        }
        static void Main(string[] args)
        {
            // Which SOLID principle is violated here ?

            /* 
                a) Single Responsibility Principle
                b) Liskov Substitution Principle
                c) Interface Segregation Principle
                d) Dependency Inversion Principle
             */
        }
    }
}

