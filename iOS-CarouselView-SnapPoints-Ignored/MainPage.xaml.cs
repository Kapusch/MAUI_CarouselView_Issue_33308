namespace iOS_CarouselView_SnapPoints_Ignored;

public partial class MainPage : ContentPage
{
    public IReadOnlyList<CardItem> Cards { get; }

    public MainPage()
    {
        InitializeComponent();

        Cards = Enumerable
            .Range(1, 10)
            .Select(index => new CardItem { Title = $"Card {index}" })
            .ToList();

        BindingContext = this;
    }

    private void OnCarouselPositionChanged(object? sender, PositionChangedEventArgs e)
    {
        UpdateIndexLabel(e.CurrentPosition);
    }

    private void UpdateIndexLabel(int position)
    {
        CurrentIndexLabel.Text = $"Index: {position + 1} / {Cards.Count}";
    }
}

public class CardItem
{
    public string Title { get; set; } = string.Empty;
}
