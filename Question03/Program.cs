using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Try Block");
                throw new Exception("Error!");
            }
            finally
            {
                Console.WriteLine("Finally Block");
            }

            /* 
            a) Only "Try Block" is printed  
            b) "Try Block" and "Finally Block" are printed, then exception propagates
            c) Only "Finally Block" is printed
            d) Compile Time Error

            output
            a) Only "Try Block" is printed 
            */





        }
    }
}
