using System.Collections.ObjectModel;
using TestCollectionView.Models;

namespace TestCollectionView.ViewModels;

public class MainViewModel
{
    public ObservableCollection<Item> Items { get; } = new();

    public MainViewModel()
    {
        LoadSampleData();
    }

    private void LoadSampleData()
    {
        Items.Add(new Item
        {
            Name = "Tomatoes",
            Description = "Fresh red tomatoes perfect for salads",
            ImageUrl = "dotnet_bot.png"
        });
        Items.Add(new Item
        {
            Name = "Bananas",
            Description = "Ripe yellow bananas from tropical farms",
            ImageUrl = "dotnet_bot.png"
        });
        Items.Add(new Item
        {
            Name = "Apples",
            Description = "Crisp and juicy apples from local orchards",
            ImageUrl = "dotnet_bot.png"
        });
        Items.Add(new Item
        {
            Name = "Carrots",
            Description = "Orange carrots rich in vitamins",
            ImageUrl = "dotnet_bot.png"
        });
        Items.Add(new Item
        {
            Name = "Broccoli",
            Description = "Green broccoli packed with nutrients",
            ImageUrl = "dotnet_bot.png"
        });
        Items.Add(new Item
        {
            Name = "Oranges",
            Description = "Sweet citrus oranges full of vitamin C",
            ImageUrl = "dotnet_bot.png"
        });
        Items.Add(new Item
        {
            Name = "Grapes",
            Description = "Juicy seedless grapes for snacking",
            ImageUrl = "dotnet_bot.png"
        });
        Items.Add(new Item
        {
            Name = "Spinach",
            Description = "Fresh spinach leaves for healthy meals",
            ImageUrl = "dotnet_bot.png"
        });
    }
}
