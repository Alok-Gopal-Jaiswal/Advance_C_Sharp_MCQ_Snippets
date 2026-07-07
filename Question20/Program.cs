using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question20
{
    internal class Program
    {
        class Alarm
        {
            public event Action Ring;
            public void Trigger() => Ring?.Invoke();
        }

        class Program1
        {
            static void Main()
            {
                Alarm a = new Alarm();
                a.Ring += () => Console.WriteLine("Ringing!");
                a.Trigger();
            }
        }

        static void Main(string[] args)
        {
            //  What is the output ?

        }
    }
}
                        /*
                        a) No output
                        b) Ringing!
                        c) Compile Time Error
                        d) NullReferenceException
                         output 
                         b  "Ringing!"     // <-Subscriber attached, event invoked 
                        */
