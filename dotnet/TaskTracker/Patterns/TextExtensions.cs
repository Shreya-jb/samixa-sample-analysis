namespace SampleTasks.Patterns;

public static class TextExtensions
{
    public static string Slugify(this string value) =>
        value.Trim().ToLowerInvariant().Replace(' ', '-');
}
