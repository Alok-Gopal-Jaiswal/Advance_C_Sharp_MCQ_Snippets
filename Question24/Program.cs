using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Question24
{
    internal class Program
    {


        static void Main(string[] args)
        {

            //What is the output ?

        List<int> nums = new List<int> { 1, 2, 3, 4, 5 };
            var result = nums.Where(n => n % 2 == 0);
            nums.Add(6);
            foreach (var n in result)
                Console.Write(n + " ");

        }
    }
}
                        /*
                         * // a) 2 4
                        //b) 2 4 6
                        //c) 6
                        //d) 2 4 6(order not guaranteed)

                        // Output 
                        //b) 2 4 6
                        */
