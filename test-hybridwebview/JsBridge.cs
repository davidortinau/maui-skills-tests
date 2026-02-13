namespace TestHybridWebView;

/// <summary>
/// Bridge class that exposes C# methods to JavaScript.
/// Methods on this class can be called from JS using window.HybridWebView.InvokeDotNet('MethodName', [params])
/// </summary>
public class JsBridge
{
    private readonly Action<string> _logCallback;

    public JsBridge(Action<string> logCallback)
    {
        _logCallback = logCallback;
    }

    /// <summary>
    /// Called from JS: window.HybridWebView.InvokeDotNet('Greet', ['name'])
    /// </summary>
    public string Greet(string name)
    {
        var result = $"Hello, {name} from C#!";
        _logCallback($"C#: Greet(\"{name}\") called, returning: {result}");
        return result;
    }

    /// <summary>
    /// Called from JS: window.HybridWebView.InvokeDotNet('GetPerson', [id])
    /// </summary>
    public Person GetPerson(int id)
    {
        _logCallback($"C#: GetPerson({id}) called");
        return new Person
        {
            Id = id,
            Name = $"Person_{id}_FromCSharp",
            Email = $"csharp_person{id}@example.com"
        };
    }
}
