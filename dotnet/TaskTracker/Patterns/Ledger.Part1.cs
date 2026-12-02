namespace SampleTasks.Patterns;

public partial class Ledger
{
    private readonly List<int> _entries = new();

    public int Record(int amount)
    {
        _entries.Add(amount);
        return Recalculate();
    }
}
