using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Question28
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread t = new Thread(() =>
            {
                Console.Write("A");
            });

            t.Start();

            Console.Write("B");
        }
    }
}
                    /*
                     Possible Output?

                        A) AB only

                        B) BA only

                        C) Either AB or BA

                        D) Compile Error

                        ✅ Answer: BA only
                    */
