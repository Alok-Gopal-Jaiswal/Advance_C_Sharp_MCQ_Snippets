using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Question08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // What happens here?

            Task t = Task.Run(() => throw new Exception("Task failed"));
            try
            {
                t.Wait();
            }
            catch (AggregateException ex)
            {
                Console.WriteLine(ex.InnerException.Message);
            }

            /*
                a) Task failed
                b) AggregateException.Message is printed directly
                c) Compile Time Error
                d) Nothing is printed, exception is swallowed
            */

        }
    }
}
