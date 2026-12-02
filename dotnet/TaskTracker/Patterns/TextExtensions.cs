namespace SampleTasks.Patterns;

public static class TextExtensions
{
    // padding line 1
    // padding line 2
    // padding line 3

    public static string Shout(this string value) => value.ToUpperInvariant();

    public static string Slugify(this string value) =>
        value.Trim().ToLowerInvariant().Replace(' ', '-');
}
