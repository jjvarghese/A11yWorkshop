using Microsoft.Maui.Handlers;

namespace A11yLab.Labs.Lab2;

public static class SelectableCardAccessibility
{
    public static void Register()
    {
        ContentViewHandler.Mapper.AppendToMapping("SelectableCardSemantics", (handler, view) =>
        {
            if (view is SelectableCard card)
            {
                Apply(handler, card);
            }
        });
    }

    // Called on state changes. Handler is null until the control is attached,
    // so the mapper above covers the initial application.
    public static void Update(SelectableCard card)
    {
        if (card.Handler is not null)
        {
            Apply(card.Handler, card);
        }
    }

    static void Apply(IElementHandler handler, SelectableCard card)
    {
#if ANDROID
        // TODO(lab2): accessibility delegate: class name, selected state, hint, description
#elif IOS
        // TODO(lab2): IsAccessibilityElement, label, traits, hint
#endif
    }
}