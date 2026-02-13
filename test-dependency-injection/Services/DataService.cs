namespace TestDependencyInjection.Services;

/// <summary>
/// Implementation of IDataService - registered as singleton
/// </summary>
public class DataService : IDataService
{
    private readonly List<string> _items = new()
    {
        "Item 1 - From DataService",
        "Item 2 - From DataService", 
        "Item 3 - From DataService"
    };

    public Task<List<string>> GetItemsAsync()
    {
        return Task.FromResult(_items);
    }

    public string GetWelcomeMessage()
    {
        return "Data provided by IDataService (Singleton)";
    }
}
