using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Question10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // What is the output ?

List<int> nums = new List<int> { 1, 2, 3 };
            nums.Add("4");

            /*
            a) Runs fine, prints 4 elements
            b) Compile Time Error(type mismatch)
            c) Runtime Error only
            d) Adds "4" as 4

             output
             b) Compile Time Error(type mismatch)
            */
        }
    }
}
