using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Question22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // What is the likely output behavior?

            Thread t = new Thread(() => Console.WriteLine("Thread Running"));
            t.Start();
            Console.WriteLine("Main Running");

        }
    }
}
                 /*
                a) Always prints "Main Running" first, then "Thread Running"
                b) Always prints "Thread Running" first
                c) Order is not guaranteed(depends on OS scheduling)
                d) Compile Time Error
                 */