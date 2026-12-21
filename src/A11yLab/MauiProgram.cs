using A11yLab.Labs.Lab2;
using Microsoft.Extensions.Logging;

namespace A11yLab;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        SelectableCardAccessibility.Register();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}