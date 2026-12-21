using System.Text;

namespace A11yLab.Logic;

public sealed record A11yNode(
    string? Label,
    string? Role,
    string? State,
    string? Hint,
    IReadOnlyList<A11yNode> Children);

public static class TreeTranscript
{
    public static string Render(IEnumerable<A11yNode> roots)
    {
        var sb = new StringBuilder();

        foreach (var root in roots)
        {
            Append(sb, root, 0);
        }

        return sb.ToString().TrimEnd();
    }

    static void Append(StringBuilder sb, A11yNode node, int depth)
    {
        var speech = Speak(node);
        var childDepth = depth;

        if (speech is not null)
        {
            sb.Append(' ', depth * 2).AppendLine(speech);
            childDepth = depth + 1;
        }

        foreach (var child in node.Children)
        {
            Append(sb, child, childDepth);
        }
    }

    static string? Speak(A11yNode node)
    {
        var parts = new List<string>(4);
        AddIfPresent(parts, node.Label);
        AddIfPresent(parts, node.Role);
        AddIfPresent(parts, node.State);
        AddIfPresent(parts, node.Hint);
        return parts.Count == 0 ? null : string.Join(", ", parts);
    }

    static void AddIfPresent(List<string> parts, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            parts.Add(value.Trim());
        }
    }
}