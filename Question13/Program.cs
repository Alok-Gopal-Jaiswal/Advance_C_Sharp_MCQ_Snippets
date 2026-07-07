using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Question13
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //  What does this code do?

File.WriteAllText("data.txt", "Hello World");
            string content = File.ReadAllText("data.txt");
            Console.WriteLine(content);
            /*
            a) Throws FileNotFoundException
            b) Prints "Hello World"
            c) Prints empty string
            d) Compile Time Error

             Output
            b) Prints "Hello World"

                */
        }
    }
}
