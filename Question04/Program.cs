using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // What is the output ?

try
            {
                int a = 10, b = 0;
                Console.WriteLine(a / b);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Divide Error: " + ex.Message);
            }

            /*
            a) Infinity
            b) Divide Error: Attempted to divide by zero. 
            c) Compile Time Error
            d) 0

            output 
            b) Divide Error: Attempted to divide by zero.
            */
        }
    }
}
