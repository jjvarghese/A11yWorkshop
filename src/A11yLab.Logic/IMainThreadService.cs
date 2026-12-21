namespace A11yLab.Logic;

public interface IMainThreadService
{
    bool IsMainThread { get; }

    void BeginInvokeOnMainThread(Action action);
}