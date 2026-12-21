using A11yLab.Logic;

namespace A11yLab.A11y;

public static class TreeDump
{
    public static string Capture(Page page)
    {
        var platformView = page.Handler?.PlatformView;

#if ANDROID
        if (platformView is Android.Views.View root)
        {
            return TreeTranscript.Render([ToNode(root)]);
        }
#elif IOS
        if (platformView is UIKit.UIView root)
        {
            return TreeTranscript.Render([ToNode(root)]);
        }
#endif
        return string.Empty;
    }

#if ANDROID
    static A11yNode ToNode(Android.Views.View view)
    {
        var importance = view.ImportantForAccessibility;
        var hidden = importance == Android.Views.ImportantForAccessibility.NoHideDescendants;
        var excluded = importance == Android.Views.ImportantForAccessibility.No;
        var children = new List<A11yNode>();

        if (!hidden && view is Android.Views.ViewGroup group)
        {
            for (var i = 0; i < group.ChildCount; i++)
            {
                var child = group.GetChildAt(i);

                if (child is not null)
                {
                    children.Add(ToNode(child));
                }
            }
        }

        if (hidden || excluded)
        {
            return new A11yNode(null, null, null, null, children);
        }

        var label = view.ContentDescription ?? (view as Android.Widget.TextView)?.Text;
        var role = view.Clickable ? "button" : null;
        return new A11yNode(label, role, view.Selected ? "selected" : null, null, children);
    }
#elif IOS
    static A11yNode ToNode(UIKit.UIView view)
    {
        if (view.Hidden || view.AccessibilityElementsHidden)
        {
            return new A11yNode(null, null, null, null, []);
        }

        if (view.IsAccessibilityElement)
        {
            var traits = view.AccessibilityTraits;
            string? role = null;

            if (traits.HasFlag(UIKit.UIAccessibilityTrait.Header))
            {
                role = "heading";
            }
            else if (traits.HasFlag(UIKit.UIAccessibilityTrait.Button))
            {
                role = "button";
            }

            var state = traits.HasFlag(UIKit.UIAccessibilityTrait.Selected) ? "selected" : null;
            return new A11yNode(view.AccessibilityLabel, role, state, view.AccessibilityHint, []);
        }

        // TODO(lab6 stretch): honour view.AccessibilityElements when set explicitly.
        var children = new List<A11yNode>();

        foreach (var subview in view.Subviews)
        {
            children.Add(ToNode(subview));
        }

        return new A11yNode(null, null, null, null, children);
    }
#endif
}