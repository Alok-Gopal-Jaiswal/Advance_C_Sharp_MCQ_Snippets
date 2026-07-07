using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // What will happen ?

Dictionary<string, int> dict = new Dictionary<string, int>();
            dict.Add("a", 1);
            dict.Add("a", 2);

        }
    }
}
                    /*
                        //a) Overwrites value of "a" to 2
                        //b) Throws ArgumentException(duplicate key)
                        //c) Silently ignores the second add
                        //d) Compile Time Error

                        //output 
                        //b) Throws ArgumentException(duplicate key)
                    */