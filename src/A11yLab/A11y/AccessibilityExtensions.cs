using Microsoft.Maui.Accessibility;

namespace A11yLab.A11y;

public static class AccessibilityExtensions
{
    public static void RequestAccessibilityFocus(this VisualElement element)
    {
        // TODO(lab4): baseline only. Replace with per-platform implementations.
        element.SetSemanticFocus();
    }

    public static void Announce(string message)
    {
        SemanticScreenReader.Default.Announce(message);
    }
}