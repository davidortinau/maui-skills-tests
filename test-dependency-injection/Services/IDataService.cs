namespace TestDependencyInjection.Services;

/// <summary>
/// Interface for data service - enables testability through mocking
/// </summary>
public interface IDataService
{
    Task<List<string>> GetItemsAsync();
    string GetWelcomeMessage();
}
