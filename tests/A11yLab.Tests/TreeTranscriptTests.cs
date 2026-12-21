using A11yLab.Logic;

namespace A11yLab.Tests;

[TestFixture]
public class TreeTranscriptTests
{
    [Test]
    public void Render_SkipsSilentContainers_AndIndentsSpokenChildren()
    {
        var button = new A11yNode("Add to favourites", "button", null, null, []);
        var card = new A11yNode("Kettle, $49", "button", null, "Double tap to open", [button]);
        var container = new A11yNode(null, null, null, null, [card]);

        var transcript = TreeTranscript.Render([container]);

        Assert.That(transcript, Is.EqualTo(
            "Kettle, $49, button, Double tap to open\n" +
            "  Add to favourites, button".Replace("\n", Environment.NewLine)));
    }

    // TODO(lab6): golden-file test comparing a captured device transcript to Snapshots/lab1.txt
}