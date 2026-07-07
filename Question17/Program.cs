using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question17
{
    internal class Program
    {
        delegate int Operation(int x, int y);

        static int Add(int a, int b) => a + b;

        
        static void Main(string[] args)
        {
            // What is the output ?

            Operation op = Add;
            Console.WriteLine(op(5, 3));
        }
    }
}

            /*
             //a) 5
            //b) 3
            //c) 8
            //d) Compile Time Error

            // output 
            // c) 8
            */