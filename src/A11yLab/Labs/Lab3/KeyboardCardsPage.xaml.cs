namespace A11yLab.Labs.Lab3;

public partial class KeyboardCardsPage : ContentPage
{
    int _activations;

    public KeyboardCardsPage()
    {
        InitializeComponent();
    }

    void OnCardTapped(object? sender, TappedEventArgs e)
    {
        Record($"Card: {e.Parameter}");
    }

    void OnHeaderTapped(object? sender, TappedEventArgs e)
    {
        Record("Header row");
    }

    void OnSeeAll(object? sender, EventArgs e)
    {
        Record("See all button");
    }

    void Record(string source)
    {
        _activations++;
        ActivationLabel.Text = $"Activation {_activations}: {source}";
    }
}