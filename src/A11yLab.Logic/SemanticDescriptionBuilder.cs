namespace A11yLab.Logic;

public static class SemanticDescriptionBuilder
{
    public static string Build(
        string? title,
        string? subtitle,
        string? price,
        bool isSelected,
        int? position = null,
        int? total = null)
    {
        var parts = new List<string>(5);

        if (!string.IsNullOrWhiteSpace(title))
        {
            parts.Add(title.Trim());
        }

        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            parts.Add(subtitle.Trim());
        }

        if (!string.IsNullOrWhiteSpace(price))
        {
            parts.Add(price.Trim());
        }

        if (isSelected)
        {
            parts.Add("selected");
        }

        if (position is > 0 && total is > 0)
        {
            parts.Add($"{position} of {total}");
        }

        return string.Join(", ", parts);
    }
}