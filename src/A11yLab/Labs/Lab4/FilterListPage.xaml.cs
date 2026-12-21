namespace A11yLab.Labs.Lab4;

public sealed record ShopItem(int Id, string Name, string Price, bool IsFavourite);

public partial class FilterListPage : ContentPage
{
    readonly List<ShopItem> _all = Enumerable.Range(1, 40)
        .Select(i => new ShopItem(i, $"Product {i}", $"${(i * 7) % 90 + 9}.00", i % 3 == 0))
        .ToList();

    bool _onlyFavourites;

    public FilterListPage()
    {
        InitializeComponent();
        Apply();
    }

    void OnReload(object? sender, EventArgs e)
    {
        _ = ReloadAsync();
    }

    async Task ReloadAsync()
    {
        StatusLabel.Text = "Loading…";
        await Task.Delay(600);
        Apply();

        // TODO(lab4): focus is lost after the reload, and the result count is never announced.
        // Restore focus to ReloadButton (after a Task.Yield) and announce StatusLabel.Text.
    }

    void OnToggleFavourites(object? sender, EventArgs e)
    {
        _onlyFavourites = !_onlyFavourites;
        Apply();
        // TODO(lab4): announce the new result count
    }

    void OnItemTapped(object? sender, TappedEventArgs e)
    {
        _ = DisplayAlertAsync("Item", "Opened item", "OK");
    }

    void Apply()
    {
        var items = _onlyFavourites ? _all.Where(i => i.IsFavourite).ToList() : _all;
        Items.ItemsSource = items;
        StatusLabel.Text = $"{items.Count} results";
    }
}