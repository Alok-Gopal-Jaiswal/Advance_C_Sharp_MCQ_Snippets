using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  What is the output ?

            try { throw new Exception(); }
            
            finally { Console.Write("A"); }

        }
    }
}

                                /*
                                            a)  A) A
                                           B) Exception
                                             C) A then Exception
                                            D) Compile Error
                                */

