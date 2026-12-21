using A11yLab.Logic;

namespace A11yLab.Tests;

[TestFixture]
public class SemanticDescriptionBuilderTests
{
    [Test]
    public void Build_JoinsPartsInSpokenOrder()
    {
        var result = SemanticDescriptionBuilder.Build("Kettle", "Stainless", "$49", true, 2, 10);

        Assert.That(result, Is.EqualTo("Kettle, Stainless, $49, selected, 2 of 10"));
    }

    [Test]
    public void Build_SkipsBlankParts()
    {
        var result = SemanticDescriptionBuilder.Build("Kettle", "  ", null, false);

        Assert.That(result, Is.EqualTo("Kettle"));
    }

    // TODO(lab6): add cases for position without total, and trimming.
}