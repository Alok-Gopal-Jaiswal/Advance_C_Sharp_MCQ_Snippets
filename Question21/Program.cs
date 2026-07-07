using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Question21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread t = new Thread(Work);
            t.Start();
            Console.Write("Main ");
        }

        static void Work()
        {
            Console.Write("Work ");
        }

        /*
        a) Run time error
       b) Main
       c) COmpile time error
       d) Work
        */

    }
}
