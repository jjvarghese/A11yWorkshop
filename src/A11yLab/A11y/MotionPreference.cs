namespace A11yLab.A11y;

public static class MotionPreference
{
    public static bool IsReduceMotionEnabled
    {
        get
        {
#if IOS
            return UIKit.UIAccessibility.IsReduceMotionEnabled;
#elif ANDROID
            var resolver = Android.App.Application.Context.ContentResolver;
            return Android.Provider.Settings.Global.GetFloat(
                resolver,
                Android.Provider.Settings.Global.AnimatorDurationScale,
                1f) == 0f;
#else
            return false;
#endif
        }
    }
}