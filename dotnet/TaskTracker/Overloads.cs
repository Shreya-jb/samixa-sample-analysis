using System;

namespace SampleTasks.Corner
{
    public static class Calc
    {
        // Two overloads of the same name — must stay two distinct symbols,
        // and each call below must resolve to exactly one of them.
        public static int Combine(int a, int b) => a + b;
        public static string Combine(string a, string b) => a + b;

        // Extension method — the call site value.Doubled() must resolve here.
        public static int Doubled(this int value) => value + value;

        // Generic method.
        public static T Echo<T>(T value) => value;

        public static void Run()
        {
            Combine(1, 2);         // -> Combine(int,int)
            Combine("a", "b");     // -> Combine(string,string)
            var d = 5.Doubled();   // -> Doubled(int)
            Echo<int>(7);          // -> Echo<T>
        }
    }

    // Positional record — Amount and Currency should surface as members.
    public record Money(decimal Amount, string Currency);
}

// fresh re-analysis probe 20261201T055847Z
