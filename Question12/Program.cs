using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Question12
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // What does this print ?

Dictionary<string, int> marks = new Dictionary<string, int>();
            marks["Amit"] = 90;
            marks["Amit"] = 95;
            Console.WriteLine(marks["Amit"]);

            /*
             a) 90
              b) 95
            c) Runtime Error(duplicate key)
            d) Compile Time Error
            OUTPUT
            b) 95
            */
        }
    }
}
