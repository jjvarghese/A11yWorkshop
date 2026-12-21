namespace A11yLab.Labs.Lab2;

public sealed class CustomControlsPage : ContentPage
{
    public CustomControlsPage()
    {
        Title = "Lab 2 – Custom controls";

        var heading = new Label { Text = "Choose a plan", FontSize = 24, FontAttributes = FontAttributes.Bold };
        SemanticProperties.SetHeadingLevel(heading, SemanticHeadingLevel.Level1);

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 12,
                Children =
                {
                    heading,
                    new SelectableCard { Title = "Basic", Subtitle = "1 user, community support" },
                    new SelectableCard { Title = "Team", Subtitle = "10 users, email support" },
                    new SelectableCard { Title = "Enterprise", Subtitle = "Unlimited users, dedicated support" },
                },
            },
        };
    }
}