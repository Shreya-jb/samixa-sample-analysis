namespace SampleTasks.Patterns;

public class PatternHost
{
    public string Label { get => BuildLabel(); }

    private static string BuildLabel() => "host";

    public static bool IsOpenEntry(int amount) => amount > 0;

    public T Pick<T>(IEnumerable<T> items) => items.First();

    public async Task<int> LoadAsync()
    {
        await Task.Delay(1);
        return ComputeTotal();
    }

    private int ComputeTotal() => 42;

    public string Run(List<int> amounts)
    {
        var slug = "Weekly Report".Slugify();
        var open = amounts.Where(a => IsOpenEntry(a)).ToList();
        var first = Pick(open);
        var ledger = new Ledger();
        ledger.Record(first);
        return slug + Label;
    }
}
