namespace A11yLab.Logic;

public sealed class SingleSelectionGroup<T> where T : class
{
    readonly IMainThreadService _mainThread;
    T? _current;

    public SingleSelectionGroup(IMainThreadService mainThread)
    {
        _mainThread = mainThread;
    }

    public T? Current => _current;

    public event Action<T?, T?>? SelectionChanged;

    public bool TrySelect(T item)
    {
        if (!_mainThread.IsMainThread)
        {
            _mainThread.BeginInvokeOnMainThread(() => TrySelect(item));
            return false;
        }

        if (ReferenceEquals(_current, item))
        {
            return false;
        }

        var previous = _current;
        _current = item;
        SelectionChanged?.Invoke(previous, item);
        return true;
    }
}