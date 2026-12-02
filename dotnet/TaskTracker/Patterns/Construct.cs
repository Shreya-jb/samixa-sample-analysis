namespace SampleTasks.Patterns;

public class WithCtor
{
    public WithCtor() { }
}

public class NoCtor
{
}

public class Builder
{
    public object MakeWith() => new WithCtor();

    public object MakeWithout() => new NoCtor();
}
