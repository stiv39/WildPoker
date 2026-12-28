using System.Diagnostics;
using System.Globalization;
using Microsoft.Maui.Controls.Shapes;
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
    private const uint CollapseLength = 800;
    private const int PauseAfterCollapseMs = 400;
    private const int DelayBetweenCards = 70;
    private const int DelayBetweenStrikes = 40;
    private const double GatheredCardScale = 0.8;
    private const double GatheredCardSpacing = 90;
    private const double DamageLabelWidth = 130;

    // Width of a card in the hand with its margins, and how far cards may slide over each other.
    private const double CardSlotWidth = 116;
    private const double MaxCardOverlap = -80;

    // Size of the castle pictures (all the same), and the height of the strip of grass at their bottom that stays in place.
    private const double CastlePictureWidth = 320;
    private const double CastlePictureHeight = 260;
    private const double CastleGroundHeight = 12;
    private const int CastlePieceColumns = 7;
    private const int CastlePieceRows = 5;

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
        viewModel.AnimateCastleCollapse = AnimateCastleCollapse;

        // Every battle starts with a new deck, and with a castle that is standing again.
        viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(GamePageViewModel.Deck))
            {
                RestoreCastle();
            }
        };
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

        // The damage is counted to the right of the cards, so move the cards a little to the left.
        var middle = PositionOnPage(PlayArea).Offset(PlayArea.Width / 2 - DamageLabelWidth / 2, PlayArea.Height / 2);
        await WithTimeout(Task.WhenAll(copies.Select((copy, index) =>
            FlyTo(copy, middle.Offset((index - (copies.Count - 1) / 2.0) * GatheredCardSpacing, 0), GatheredCardScale, index * DelayBetweenCards, Easing.CubicOut))));

        // Stop early when a new battle has started in the meantime.
        if (viewModel.Deck == deck)
        {
            var damageLabel = CreateDamageLabel(middle.Offset((copies.Count * GatheredCardSpacing + DamageLabelWidth) / 2, 0));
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
            FontSize = 52,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#FFE08A"),
            Shadow = new Shadow { Brush = Brush.Black, Offset = new Point(0, 2), Radius = 6, Opacity = 0.9f },
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center
        };

        AbsoluteLayout.SetLayoutBounds(label, new Rect(center.X - DamageLabelWidth / 2, center.Y - 40, DamageLabelWidth, 80));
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

    // The castle rumbles, breaks into pieces that fall to the ground, and stays a pile of rubble until the next battle.
    private async Task AnimateCastleCollapse()
    {
        if (!CastleImage.IsLoaded)
        {
            return;
        }

        var viewModel = (GamePageViewModel)BindingContext;
        var deck = viewModel.Deck;

        await WithTimeout(ShakeCastle());

        if (viewModel.Deck != deck)
        {
            return;
        }

        // The picture keeps its proportions, so find where it really is inside the image view.
        double scale = Math.Min(CastleImage.Width / CastlePictureWidth, CastleImage.Height / CastlePictureHeight);
        var picture = new Size(CastlePictureWidth * scale, CastlePictureHeight * scale);
        var bounds = new Rect(new Point(0, (CastleImage.Height - picture.Height) / 2), picture);

        // The layer is centred like the castle, so the rubble stays in place when the window is resized.
        RubbleLayer.WidthRequest = picture.Width;

        double groundHeight = CastleGroundHeight * scale;
        double groundTop = picture.Height - groundHeight;

        var pieceSize = new Size(picture.Width / CastlePieceColumns, groundTop / CastlePieceRows);
        var pieces = new List<(Image Image, Rect Area)>();

        for (int row = 0; row < CastlePieceRows; row++)
        {
            for (int column = 0; column < CastlePieceColumns; column++)
            {
                var area = new Rect(new Point(column * pieceSize.Width, row * pieceSize.Height), pieceSize);
                pieces.Add((AddCastlePiece(bounds, area), area));
            }
        }

        AddCastlePiece(bounds, new Rect(0, groundTop, picture.Width, groundHeight));

        // Give the pieces time to load their image before hiding the castle, so nothing flickers.
        await Task.Delay(60);

        if (viewModel.Deck != deck)
        {
            return;
        }

        CastleImage.Opacity = 0;

        await WithTimeout(Task.WhenAll(
            Task.WhenAll(pieces.Select(x => DropCastlePiece(x.Image, x.Area, groundTop))),
            RaiseDust(bounds, groundTop)));

        await Task.Delay(PauseAfterCollapseMs);
    }

    private Image AddCastlePiece(Rect bounds, Rect area)
    {
        var piece = new Image
        {
            Source = CastleImage.Source,
            Aspect = Aspect.AspectFit,
            Clip = new RectangleGeometry(area),

            // Turn around the middle of the piece, not of the whole picture.
            AnchorX = area.Center.X / bounds.Width,
            AnchorY = area.Center.Y / bounds.Height
        };

        AbsoluteLayout.SetLayoutBounds(piece, bounds);
        RubbleLayer.Add(piece);

        return piece;
    }

    private static async Task DropCastlePiece(Image piece, Rect area, double groundTop)
    {
        var random = Random.Shared;

        // Lower pieces give way first.
        double height = groundTop - area.Bottom;
        await Task.Delay((int)(height / groundTop * 200) + random.Next(80));

        double pileHeight = random.NextDouble() * area.Height * 0.9;
        double drift = (random.NextDouble() - 0.5) * area.Width * 1.6;

        await Task.WhenAll(
            piece.TranslateTo(drift, height - pileHeight, CollapseLength, Easing.BounceOut),
            piece.RotateTo(random.Next(-75, 76), CollapseLength, Easing.CubicOut));
    }

    private async Task RaiseDust(Rect bounds, double groundTop)
    {
        const int cloudCount = 7;
        double size = bounds.Width / 4;
        var clouds = new List<BoxView>();

        for (int i = 0; i < cloudCount; i++)
        {
            var cloud = new BoxView { Color = Colors.LightGray, CornerRadius = size / 2, Opacity = 0, Scale = 0.3 };
            double center = bounds.X + bounds.Width * (i + 0.5) / cloudCount;

            AbsoluteLayout.SetLayoutBounds(cloud, new Rect(center - size / 2, bounds.Y + groundTop - size * 0.7, size, size));
            RubbleLayer.Add(cloud);
            clouds.Add(cloud);
        }

        await Task.Delay(200);
        clouds.ForEach(x => x.Opacity = 0.5);

        await Task.WhenAll(clouds.Select(x => Task.WhenAll(
            x.ScaleTo(1.4, CollapseLength, Easing.CubicOut),
            x.TranslateTo(0, -size * 0.4, CollapseLength, Easing.CubicOut),
            x.FadeTo(0, CollapseLength, Easing.CubicIn))));

        clouds.ForEach(x => RubbleLayer.Remove(x));
    }

    private void RestoreCastle()
    {
        RubbleLayer.Clear();
        CastleImage.Opacity = 1;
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

    // The back button of an Android phone does not use the back arrow's command.
    protected override bool OnBackButtonPressed()
    {
        ((GamePageViewModel)BindingContext).GoBackCommand.Execute(null);
        return true;
    }

    private void OnCardAdded(object? sender, ElementEventArgs e)
    {
        Dispatcher.Dispatch(UpdateHandSpacing);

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

    private void OnCardRemoved(object? sender, ElementEventArgs e) => Dispatcher.Dispatch(UpdateHandSpacing);

    private void OnHandSizeChanged(object? sender, EventArgs e) => UpdateHandSpacing();

    // Cards overlap when the hand is too wide, so all of them stay visible without scrolling.
    private void UpdateHandSpacing()
    {
        int count = HandLayout.Children.Count;

        if (count < 2 || HandScroll.Width <= 0)
        {
            return;
        }

        double spacing = (HandScroll.Width - count * CardSlotWidth) / (count - 1);
        HandLayout.Spacing = Math.Clamp(spacing, MaxCardOverlap, 1);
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
