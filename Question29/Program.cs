using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();

            list.Add(10);

            foreach (var i in list)
            {
                list.Add(20);
            }
        }
    }
}
                    /*
                     A) //10 20
                  
                    B) Infinite Loop

                    C) InvalidOperationException

                    D) Compile Error

                    ✅ Answer: C
                    */
