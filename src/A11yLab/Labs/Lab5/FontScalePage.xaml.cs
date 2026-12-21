namespace A11yLab.Labs.Lab5;

public partial class FontScalePage : ContentPage
{
    bool _pulsing;

    public FontScalePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _pulsing = true;
        _ = PulseAsync();
    }

    protected override void OnDisappearing()
    {
        _pulsing = false;
        base.OnDisappearing();
    }

    async Task PulseAsync()
    {
        // TODO(lab5): respect A11y.MotionPreference.IsReduceMotionEnabled
        while (_pulsing)
        {
            await PulseDot.ScaleToAsync(1.6, 500);
            await PulseDot.ScaleToAsync(1.0, 500);
        }
    }
}