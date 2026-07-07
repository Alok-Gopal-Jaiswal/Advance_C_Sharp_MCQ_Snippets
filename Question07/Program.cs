using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // What is the behavior of this code ?
async Task<int> DoWorkAsync()
            {
                throw new Exception("Failed");
            }

            async Task Main()
            {
                try
                {
                    await DoWorkAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Caught: " + ex.Message);
                }
            }
            /*
            a) Exception is lost since it's async
            b) Caught: Failed — await unwraps the exception normally
            c) Throws AggregateException instead
            d) Compile Time Error


            output 
            b) Caught: Failed — await unwraps the exception normally
        */
            }
    }
}
