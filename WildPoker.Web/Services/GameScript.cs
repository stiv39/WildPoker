using Microsoft.JSInterop;
using WildPoker.Models;

namespace WildPoker.Web.Services;

// Calls the functions in wwwroot/game.js.
public class GameScript(IJSRuntime js)
{
    public ValueTask StartAsync<T>(DotNetObjectReference<T> app) where T : class => js.InvokeVoidAsync("wildPoker.start", app);

    // Asks before leaving the website while a game is running, and catches the browser's back button.
    public ValueTask SetPageAsync(bool isMenu, bool isGameRunning) => js.InvokeVoidAsync("wildPoker.setPage", isMenu, isGameRunning);

    public Task AnimateAttackAsync(IReadOnlyList<Card> cards, int damage) =>
        js.InvokeVoidAsync("wildPoker.animateAttack", GetNames(cards), damage).AsTask();

    public Task AnimateCardsLeavingAsync(IReadOnlyList<Card> cards) =>
        js.InvokeVoidAsync("wildPoker.animateCardsLeaving", (object)GetNames(cards)).AsTask();

    public Task AnimateCastleHitAsync() => js.InvokeVoidAsync("wildPoker.animateCastleHit").AsTask();

    public Task AnimateCastleCollapseAsync() => js.InvokeVoidAsync("wildPoker.animateCastleCollapse").AsTask();

    public void RestoreCastle() => ((IJSInProcessRuntime)js).InvokeVoid("wildPoker.restoreCastle");

    public string LoadScores() => ((IJSInProcessRuntime)js).Invoke<string>("wildPoker.loadScores");

    public void SaveScores(string scores) => ((IJSInProcessRuntime)js).InvokeVoid("wildPoker.saveScores", scores);

    public string LoadNickname() => ((IJSInProcessRuntime)js).Invoke<string>("wildPoker.loadNickname");

    public void SaveNickname(string nickname) => ((IJSInProcessRuntime)js).InvokeVoid("wildPoker.saveNickname", nickname);

    private static string[] GetNames(IReadOnlyList<Card> cards) => [.. cards.Select(x => x.ImageName)];
}
