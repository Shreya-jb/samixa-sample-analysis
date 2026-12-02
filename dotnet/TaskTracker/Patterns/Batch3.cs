using static SampleTasks.Patterns.MathHelpers;

namespace SampleTasks.Patterns;

public static class MathHelpers
{
    public static int Square(int v) => v * v;
}

public class Animal
{
    public virtual string Speak() => Describe();
    protected string Describe() => "animal";
}

public class Dog : Animal
{
    public override string Speak()
    {
        var b = base.Speak();
        return b + Bark();
    }

    private string Bark() => "woof";
}

public class Batch3Host
{
    private int _size;

    public int Size
    {
        get => _size;
        set => _size = Clamp(value);
    }

    private static int Clamp(int v) => Math.Max(0, v);

    private static string Fmt(int v) => v.ToString();

    public string Use(List<int> values, Dog? dog)
    {
        var sq = Square(3);
        var q = from v in values where IsEven(v) select Fmt(v);
        var text = $"{Fmt(sq)} {dog?.Speak()}";
        return text + string.Join(",", q);
    }

    private static bool IsEven(int v) => v % 2 == 0;
}
