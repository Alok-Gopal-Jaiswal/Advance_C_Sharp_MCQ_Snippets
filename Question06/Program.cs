using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //What does this print(exception filter) ?

try
            {
                throw new IOException("Disk full");
            }
            catch (IOException ex) when (ex.Message.Contains("Network"))
            {
                Console.WriteLine("Network issue");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Other IO issue: " + ex.Message);
            }

                        /*
                     a) Network issue
                    b) Other IO issue: Disk full
                    c) Both catch blocks execute
                    d) Unhandled exception, program crashes

                     output
                     b) Other IO issue: Disk full
                     /*
        }
    }
}
