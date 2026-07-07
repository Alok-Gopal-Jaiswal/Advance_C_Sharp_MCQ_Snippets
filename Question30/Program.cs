using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Question30
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Action a = null;

            a?.Invoke();

            Console.Write("Done");

        }
    }
}
                            /*
                            //Output?

                            //  A) NullReferenceException

                            //  B) Done

                            //  C) Compile Error

                            // D) Runtime Error

                            // ✅ Answer: B Done
                            */



