using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exception Handling 
            //What will be the output ?
         try
            {
                int[] arr = new int[3];
                arr[5] = 10;
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Caught Index Error");
            }
            catch (Exception)
            {
                Console.WriteLine("Caught General Error");
            }

            /*
            a) Caught General Error
            b) Caught Index Error
            c) Compile Time Error
            d) Program Crashes

            output option
            b)Caught Index Error
            */

        }
    }
}
