using System.Diagnostics;
using System.Globalization;
using WildPoker.Converters;
using WildPoker.Models;
using WildPoker.ViewModels;

namespace WildPoker.Views;

public partial class GamePage : ContentPage
{
    private const uint CardAnimationLength = 250;
    private const uint FlightLength = 400;
    private const int DamageStepMs = 40;
    private const int MaxDamageCountMs = 1000;
    private const int PauseBeforeStrikeMs = 250;
    private const int DelayBetweenCards = 70;
    private const int DelayBetweenStrikes = 40;
    private const double GatheredCardScale = 0.8;
    private const double GatheredCardSpacing = 90;

    // Upper limit, so a stalled animation can never block the game.
    private static readonly TimeSpan AnimationTimeout = TimeSpan.FromSeconds(2);

    private readonly List<Task> _arrivingCards = [];

	public GamePage(GamePageViewModel viewModel)
	{
		InitializeComponent();

        BindingContext = viewModel;
        viewModel.AnimateAttack = AnimateAttack;
        viewModel.AnimateCardsLeaving = AnimateCardsLeaving;
        viewModel.AnimateCastleHit = AnimateCastleHit;
	}

    private async Task AnimateCardsLeaving(IReadOnlyList<Card> cards) =>
        await WithTimeout(ShrinkAway(await GetCardViews(cards)));

    // Waits for cards that are still arriving, so two animations never move the same card.
    private async Task<List<VisualElement>> GetCardViews(IReadOnlyList<Card> cards)
    {
        await WithTimeout(Task.WhenAll(_arrivingCards));

        return HandLayout.Children
            .OfType<VisualElement>()
            .Where(x => x.IsLoaded && x.BindingContext is Card card && cards.Contains(card))
            .ToList();
    }

    private static Task ShrinkAway(List<VisualElement> cardViews) =>
        Task.WhenAll(cardViews.Select(x => Task.WhenAll(
            x.ScaleTo(0.3, CardAnimationLength, Easing.CubicIn),
            x.FadeTo(0, CardAnimationLength, Easing.CubicIn))));

    // Played cards gather in the middle, add up their damage and then strike the castle.
    // The hand clips its cards, so copies are flown over the page while the originals are hidden.
    private async Task AnimateAttack(IReadOnlyList<Card> cards, int damage)
    {
        var viewModel = (GamePageViewModel)BindingContext;
        var deck = viewModel.Deck;
        var cardViews = await GetCardViews(cards);
        var copies = cardViews.Select(CreateFlyingCopy).ToList();

        // Give the copies time to load their image before hiding the originals, so nothing flickers.
        await Task.Delay(60);
        cardViews.ForEach(x => x.Opacity = 0);

        var middle = new Point(RootGrid.Width / 2, PositionOnPage((VisualElement)HandLayout.Parent).Y - 75);
        await WithTimeout(Task.WhenAll(copies.Select((copy, index) =>
            FlyTo(copy, middle.Offset((index - (copies.Count - 1) / 2.0) * GatheredCardSpacing, 0), GatheredCardScale, index * DelayBetweenCards, Easing.CubicOut))));

        // Stop early when a new battle has started in the meantime.
        if (viewModel.Deck == deck)
        {
            var damageLabel = CreateDamageLabel(middle.Offset(0, -95));
            await CountUp(damageLabel, damage, () => viewModel.Deck == deck);
            await Task.Delay(PauseBeforeStrikeMs);

            if (viewModel.Deck == deck)
            {
                await WithTimeout(StrikeCastle([.. copies, damageLabel]));
            }
        }

        FlyingCardsLayer.Clear();
    }

    private Label CreateDamageLabel(Point center)
    {
        var label = new Label
        {
            Text = "0",
            FontSize = 56,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.Orange,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center
        };

        AbsoluteLayout.SetLayoutBounds(label, new Rect(center.X - 150, center.Y - 40, 300, 80));
        FlyingCardsLayer.Add(label);

        return label;
    }

    // Counts one by one. Big numbers count faster, so the player never waits longer than the maximum.
    private static async Task CountUp(Label label, int damage, Func<bool> shouldContinue)
    {
        double duration = Math.Min(damage * DamageStepMs, MaxDamageCountMs);
        var stopwatch = Stopwatch.StartNew();
        int shown = 0;

        while (shown < damage && shouldContinue())
        {
            await Task.Delay(10);

            shown = (int)(damage * Math.Min(stopwatch.ElapsedMilliseconds / duration, 1));
            label.Text = shown.ToString();
        }
    }

    private async Task StrikeCastle(List<View> attackers)
    {
        var castle = PositionOnPage(CastleImage).Offset(CastleImage.Width / 2, CastleImage.Height / 2);

        await Task.WhenAll(attackers.Select(async (attacker, index) =>
        {
            await FlyTo(attacker, castle, 0.4, index * DelayBetweenStrikes, Easing.CubicIn);
            attacker.Opacity = 0;
        }));
    }

    private Image CreateFlyingCopy(VisualElement cardView)
    {
        var image = (string)new CardImageConverter().Convert(cardView.BindingContext, typeof(ImageSource), null!, CultureInfo.InvariantCulture);
        var copy = new Image { Source = image };

        AbsoluteLayout.SetLayoutBounds(copy, new Rect(PositionOnPage(cardView), new Size(cardView.Width, cardView.Height)));
        FlyingCardsLayer.Add(copy);

        return copy;
    }

    private static async Task FlyTo(View view, Point target, double scale, int delay, Easing easing)
    {
        await Task.Delay(delay);

        var bounds = AbsoluteLayout.GetLayoutBounds(view);

        await Task.WhenAll(
            view.TranslateTo(target.X - bounds.Center.X, target.Y - bounds.Center.Y, FlightLength, easing),
            view.ScaleTo(scale, FlightLength, easing));
    }

    private async Task AnimateCastleHit()
    {
        if (CastleImage.IsLoaded)
        {
            await WithTimeout(ShakeCastle());
        }

        CastleImage.TranslationX = 0;
    }

    private async Task ShakeCastle()
    {
        foreach (int offset in new[] { -14, 14, -9, 9, -4, 0 })
        {
            await CastleImage.TranslateTo(offset, 0, 50);
        }
    }

    private Point PositionOnPage(VisualElement view)
    {
        double x = 0, y = 0;

        for (Element? element = view; element is VisualElement current && current != RootGrid; element = current.Parent)
        {
            x += current.X;
            y += current.Y;

            if (current is ScrollView scroll)
            {
                x -= scroll.ScrollX;
                y -= scroll.ScrollY;
            }
        }

        return new Point(x, y);
    }

    private void OnCardAdded(object? sender, ElementEventArgs e)
    {
        if (e.Element is not VisualElement cardView)
        {
            return;
        }

        if (cardView.IsLoaded)
        {
            StartArriving(cardView);
            return;
        }

        cardView.Loaded += OnCardLoaded;
    }

    private void OnCardLoaded(object? sender, EventArgs e)
    {
        var cardView = (VisualElement)sender!;
        cardView.Loaded -= OnCardLoaded;
        StartArriving(cardView);
    }

    private void StartArriving(VisualElement cardView)
    {
        _arrivingCards.RemoveAll(x => x.IsCompleted);
        _arrivingCards.Add(AnimateCardArriving(cardView, _arrivingCards.Count * DelayBetweenCards));
    }

    private static async Task AnimateCardArriving(VisualElement cardView, int delay)
    {
        cardView.Opacity = 0;
        cardView.TranslationX = 100;

        await Task.Delay(delay);

        if (cardView.IsLoaded)
        {
            await WithTimeout(Task.WhenAll(
                cardView.TranslateTo(0, 0, CardAnimationLength, Easing.CubicOut),
                cardView.FadeTo(1, CardAnimationLength, Easing.CubicOut)));
        }

        // Always end fully visible, even if the animation was interrupted.
        cardView.Opacity = 1;
        cardView.TranslationX = 0;
    }

    private static Task WithTimeout(Task animation) => Task.WhenAny(animation, Task.Delay(AnimationTimeout));
}
