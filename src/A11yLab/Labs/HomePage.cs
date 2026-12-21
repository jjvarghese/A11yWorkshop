using A11yLab.Labs.Lab1;
using A11yLab.Labs.Lab2;
using A11yLab.Labs.Lab3;
using A11yLab.Labs.Lab4;
using A11yLab.Labs.Lab5;

namespace A11yLab.Labs;

public sealed class HomePage : ContentPage
{
    public HomePage()
    {
        Title = "A11y Workshop";

        var stack = new VerticalStackLayout { Padding = 16, Spacing = 12 };
        SemanticProperties.SetHeadingLevel(
            new Label { Text = "Labs" },
            SemanticHeadingLevel.Level1);

        stack.Add(LabButton("Lab 1 – Broken Shop", () => new BrokenShopPage()));
        stack.Add(LabButton("Lab 2 – Custom controls", () => new CustomControlsPage()));
        stack.Add(LabButton("Lab 3 – Keyboard", () => new KeyboardCardsPage()));
        stack.Add(LabButton("Lab 4 – Lists and focus", () => new FilterListPage()));
        stack.Add(LabButton("Lab 5 – System settings", () => new FontScalePage()));

        Content = new ScrollView { Content = stack };
    }

    Button LabButton(string text, Func<Page> factory)
    {
        var button = new Button { Text = text };
        button.Clicked += (_, _) => _ = OpenAsync(factory);
        return button;
    }

    async Task OpenAsync(Func<Page> factory)
    {
        await Navigation.PushAsync(factory());
    }
}