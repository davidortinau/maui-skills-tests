using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TestSqliteDatabase.Models;
using TestSqliteDatabase.Services;

namespace TestSqliteDatabase.ViewModels;

public class MainPageViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _database;
    private string _newItemName = string.Empty;

    public MainPageViewModel(DatabaseService database)
    {
        _database = database;
        Items = new ObservableCollection<TodoItem>();
        AddItemCommand = new Command(async () => await AddItemAsync());
        DeleteItemCommand = new Command<TodoItem>(async (item) => await DeleteItemAsync(item));
        ToggleDoneCommand = new Command<TodoItem>(async (item) => await ToggleDoneAsync(item));
        LoadItemsCommand = new Command(async () => await LoadItemsAsync());
    }

    public ObservableCollection<TodoItem> Items { get; }

    public string NewItemName
    {
        get => _newItemName;
        set
        {
            _newItemName = value;
            OnPropertyChanged();
        }
    }

    public ICommand AddItemCommand { get; }
    public ICommand DeleteItemCommand { get; }
    public ICommand ToggleDoneCommand { get; }
    public ICommand LoadItemsCommand { get; }

    public async Task LoadItemsAsync()
    {
        var items = await _database.GetItemsAsync();
        Items.Clear();
        foreach (var item in items)
        {
            Items.Add(item);
        }
    }

    private async Task AddItemAsync()
    {
        if (string.IsNullOrWhiteSpace(NewItemName))
            return;

        var newItem = new TodoItem { Name = NewItemName };
        await _database.SaveItemAsync(newItem);
        NewItemName = string.Empty;
        await LoadItemsAsync();
    }

    private async Task DeleteItemAsync(TodoItem item)
    {
        await _database.DeleteItemAsync(item);
        await LoadItemsAsync();
    }

    private async Task ToggleDoneAsync(TodoItem item)
    {
        item.Done = !item.Done;
        await _database.SaveItemAsync(item);
        await LoadItemsAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
