using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Question23
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // What does `t.Join()` do?
          Thread t = new Thread(() => Console.WriteLine("Working"));
            t.Start();
            t.Join();
            Console.WriteLine("Done");
            
        }
    }
}
                                /*
                                //a) Terminates the thread immediately
                                //b) Makes the main thread wait until `t` finishes execution
                                //c) Pauses thread `t` forever
                                //d) Has no effect

                                //OuTPUT
                                //d) Has no effect
                                */
