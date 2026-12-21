using A11yLab.Logic;

namespace A11yLab.Tests;

[TestFixture]
public class SingleSelectionGroupTests
{
    sealed class FakeMainThread : IMainThreadService
    {
        public bool IsMainThread { get; set; } = true;

        public void BeginInvokeOnMainThread(Action action)
        {
            action();
        }
    }

    [Test]
    public void TrySelect_ReplacesPreviousSelection()
    {
        var group = new SingleSelectionGroup<object>(new FakeMainThread());
        var first = new object();
        var second = new object();
        object? raisedPrevious = null;
        group.SelectionChanged += (previous, _) => raisedPrevious = previous;

        group.TrySelect(first);
        group.TrySelect(second);

        Assert.That(group.Current, Is.SameAs(second));
        Assert.That(raisedPrevious, Is.SameAs(first));
    }

    [Test]
    public void TrySelect_OffMainThread_Marshals()
    {
        var thread = new FakeMainThread { IsMainThread = false };
        var group = new SingleSelectionGroup<object>(thread);

        Assert.That(group.TrySelect(new object()), Is.False);
    }
}