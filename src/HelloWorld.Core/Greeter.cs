namespace HelloWorld.Core;

/// <summary>The "business logic" of the demo: builds a greeting for a name.</summary>
public static class Greeter
{
    public const int MaxNameLength = 50;

    public static string Greet(string? name)
    {
        var cleaned = name?.Trim();

        if (string.IsNullOrEmpty(cleaned))
        {
            cleaned = "Haslimann Aufzüge AG";
        }
        else if (cleaned.Length > MaxNameLength)
        {
            cleaned = cleaned[..MaxNameLength];
        }

        return $"Hello, {cleaned}!";
    }
}
