using System.Text.RegularExpressions;
using A11yLab.A11y;

namespace A11yLab.Labs.Lab1;

public partial class BrokenShopPage : ContentPage
{
    public BrokenShopPage()
    {
        InitializeComponent();
    }

    void OnCardTapped(object? sender, TappedEventArgs e)
    {
        _ = DisplayAlertAsync("Product", "Opened product details", "OK");
    }

    void OnFavouriteClicked(object? sender, EventArgs e)
    {
        _ = DisplayAlertAsync("Favourites", "Added to favourites", "OK");
    }

    void OnPostcodeCompleted(object? sender, EventArgs e)
    {
        var valid = Regex.IsMatch(PostcodeEntry.Text ?? string.Empty, @"^\d{4}$");
        PostcodeError.Text = valid ? string.Empty : "Postcode must be 4 digits";
        PostcodeError.IsVisible = !valid;

        if (!valid)
        {
            AccessibilityExtensions.Announce(PostcodeError.Text);
        }
    }

    void OnDumpTree(object? sender, EventArgs e)
    {
        var transcript = TreeDump.Capture(this);
        System.Diagnostics.Debug.WriteLine(transcript);
        _ = DisplayAlertAsync("A11y transcript", transcript, "OK");
    }

    void OnToasterTapped(object? sender, TappedEventArgs e)
    {
        _ = DisplayAlertAsync("Product", "Opened toaster details", "OK");
    }

    void OnAddToCartClicked(object? sender, EventArgs e)
    {
        _ = DisplayAlertAsync("Cart", "Added toaster to cart", "OK");
    }
}