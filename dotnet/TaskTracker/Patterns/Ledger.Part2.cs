namespace SampleTasks.Patterns;

public partial class Ledger
{
    private int Recalculate() => _entries.Sum();
}
