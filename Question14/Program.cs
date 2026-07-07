using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // What happens if the file doesn't exist?

            using (StreamReader sr = new StreamReader("missing.txt"))
            {
                Console.WriteLine(sr.ReadToEnd());

                /*
                a) Prints empty string
                b) Throws FileNotFoundException
                c) Creates the file automatically
                d) Compile Time Error
                 output
                b) Throws FileNotFoundException
                */
            }
        }
    }
}
