using System;

namespace SampleTasks.Corner
{
    // Two unrelated classes with the same method name.
    public class Alpha
    {
        public void Process() { Console.WriteLine("A"); }
    }

    public class Beta
    {
        public void Process() { Console.WriteLine("B"); }
    }

    public static class Caller
    {
        public static void Go()
        {
            var a = new Alpha();
            a.Process();   // must link ONLY to Alpha.Process, never Beta.Process
        }
    }
}
