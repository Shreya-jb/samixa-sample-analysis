namespace SampleTasks.Corner
{
    public class Widget
    {
        public Widget() { }
        public Widget(int size) { }

        // Each factory uses exactly one constructor.
        public static Widget MakeBig() => new Widget(10);   // -> Widget(int)
        public static Widget MakeDefault() => new Widget(); // -> Widget()
    }
}
