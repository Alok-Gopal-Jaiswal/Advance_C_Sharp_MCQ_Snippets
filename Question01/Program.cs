using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Exception Handling
            int index = 6;
            int val = 44;
            int[] a = new int[5];
            try
            {
                a[index] = val;
            }
            catch (IndexOutOfRangeException)
            {
                Console.Write("Index out of bounds ");
            }
            Console.Write("Remaining program");
        }

        /*
                    1. It will output: Index out of bounds Remaining program

                    2.It will output: Bad Format Remaining program

                    3.It will output: Bad Format

                    4.It will output: Remaining program

            OUTPUT 
        1. It will output: Index out of bounds Remaining program
        */


    }
}
