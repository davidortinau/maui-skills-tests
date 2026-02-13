using System.Text.Json.Serialization;

namespace TestHybridWebView;

/// <summary>
/// Model class for Person - used in bidirectional JS/C# communication
/// </summary>
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

/// <summary>
/// JSON serialization context for HybridWebView interop.
/// Every type used in JS ↔ C# communication must be registered here.
/// </summary>
[JsonSourceGenerationOptions(
    WriteIndented = false,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(Person))]
internal partial class HybridJsonContext : JsonSerializerContext { }
