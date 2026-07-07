using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Question05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                try
                {
                    throw new InvalidOperationException("Inner");
                }
                catch (InvalidOperationException ex)
                {
                    throw new ApplicationException("Outer", ex);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message} -> {ex.InnerException?.Message}");
            }

            /*
            a) Inner->Outer
            b) Outer->Inner
            c) Outer-> null
            d) Compile Time Error

            OUTPUT
            b) Outer->Inner
            */


        }
    }
}
