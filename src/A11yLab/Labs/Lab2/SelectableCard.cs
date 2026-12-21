using A11yLab.Logic;
using Microsoft.Maui.Controls.Shapes;

namespace A11yLab.Labs.Lab2;

public sealed class SelectableCard : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(SelectableCard), string.Empty,
        propertyChanged: OnContentChanged);

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(SelectableCard), string.Empty,
        propertyChanged: OnContentChanged);

    public static readonly BindableProperty IsSelectedProperty = BindableProperty.Create(
        nameof(IsSelected), typeof(bool), typeof(SelectableCard), false,
        propertyChanged: OnContentChanged);

    readonly Label _title = new() { FontAttributes = FontAttributes.Bold };
    readonly Label _subtitle = new();
    readonly Border _border = new()
    {
        Padding = 12,
        StrokeThickness = 2,
        StrokeShape = new RoundRectangle { CornerRadius = 12 },
    };

    public SelectableCard()
    {
        _border.Content = new VerticalStackLayout { Spacing = 4, Children = { _title, _subtitle } };

        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => IsSelected = !IsSelected;
        _border.GestureRecognizers.Add(tap);

        Content = _border;
        Refresh();
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public bool IsSelected
    {
        get => (bool)GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public string AccessibleDescription =>
        SemanticDescriptionBuilder.Build(Title, Subtitle, null, false);

    static void OnContentChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((SelectableCard)bindable).Refresh();
    }

    void Refresh()
    {
        _title.Text = Title;
        _subtitle.Text = Subtitle;
        _border.Stroke = IsSelected ? Colors.DodgerBlue : Colors.Gray;
        SelectableCardAccessibility.Update(this);
    }
}