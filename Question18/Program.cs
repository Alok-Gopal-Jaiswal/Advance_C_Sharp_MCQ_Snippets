using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question18
{
    internal class Program
    {
        delegate void Show();

        static void A() => Console.Write("A");
        static void B() => Console.Write("B");

        
        static void Main(string[] args)
        {
            //What is the output (multicast delegate)?
            Show s = A;
            s += B;
            s();

            
        }
    }
}                            /*
                            a) A
                            b) B
                            c) AB
                            d) BA
                          
                             output 
                             c) AB 
                          */
