# Wild Poker

Wild Poker is a single-player card game where you attack castles with poker hands. Every castle is stronger than the last one, and after each victory you pick a flag that makes you stronger too. How many castles can you defeat?

> **Early access:** this version does not represent the final product.

## How to play

1. You get 8 cards from a standard 52-card deck.
2. Select 1 to 5 cards and press **Play** to attack. The better the poker hand, the stronger the attack.
3. Don't like your cards? Select up to 5 of them and press **Change** to swap them.
4. Bring the castle's defense power down to 0 to win. You have 3 turns and 3 card changes for each castle.
5. After a victory, choose one of three flags in the shop and move on to the next castle.

The first castle has a defense power of 50, and every next one has 100 more. If a castle is still standing after your last turn, the game is over and you start again from the first castle.

Played and changed cards don't return to the deck during a battle. Click the pack to see which cards are still in it.

## Poker hands

Attack power is the value of the hand, plus the values of the cards that form it, plus bonuses from your flags. Number cards count as their number, jacks, queens and kings as 10, and aces as 11.

| Hand | Value |
|---|---|
| High card | 5 |
| Pair | 10 |
| Two pair | 25 |
| Three of a kind | 100 |
| Straight | 125 |
| Flush | 150 |
| Full house | 200 |
| Four of a kind | 300 |
| Straight flush | 400 |

## Flags

Flags give you bonuses for the rest of the game, such as more damage, extra cards, extra turns or extra card changes.

- You can have up to 6 different flags.
- Choosing a flag you already have upgrades it. The highest level is 5.
- When all 6 slots are full, delete a flag in the shop to make room for a new one.

## Score

You get points for every castle you defeat:

- the value of each hand you played against it
- 5 points for each unused turn
- 5 points for each unused card change

For example, playing two pair three times to defeat a castle, with no turns or changes left, gives 75 points. Your 10 best scores are saved on your device, or in your browser if you play the web version, and shown on the **Top scores** page.

## Building the game

The game is written in C#. There is an app made with [.NET MAUI](https://learn.microsoft.com/dotnet/maui/), and a web version made with [Blazor WebAssembly](https://learn.microsoft.com/aspnet/core/blazor/). Both use the same game rules.

| Folder | Contents |
|---|---|
| `WildPoker.Core` | Game rules, scores and view models, shared by both versions |
| `WildPoker` | The app, and the pictures and fonts for both versions |
| `WildPoker.Web` | The web version |
| `WildPoker.Leaderboard` | Online leaderboard of the web version |

The version number of both is set in `Directory.Build.props`.

### App

You need the .NET 9 SDK with the .NET MAUI workload, or Visual Studio 2022 with the .NET MAUI workload.

- **Visual Studio:** open `WildPoker/WildPoker.sln`, choose **Windows Machine** and run it.
- **Command line, on Windows:**

  ```
  dotnet run --project WildPoker/WildPoker.csproj -f net9.0-windows10.0.19041.0
  ```

The project also targets Android, iOS and macOS, but so far the game has mainly been tested on Windows.

### Web version

You only need the .NET 9 SDK. Start the game and open http://localhost:5210:

```
dotnet run --project WildPoker.Web
```

Every change on the `master` branch that affects the web version is published to GitHub Pages by `.github/workflows/publish-web.yml`. This has to be turned on once in the repository on GitHub: **Settings > Pages > Source > GitHub Actions**.

To put it on another website, publish it yourself:

```
dotnet publish WildPoker.Web -c Release -o publish
```

Then upload everything in `publish/wwwroot`. The game needs no server code, so any static web hosting works, and it can be in any folder of the website.

The web version asks for a nickname before the first game. It is saved in the browser and can be changed in the menu.

Refreshing or closing the page ends the current game. Saved scores stay.

### Leaderboard

The web version can show the best scores of all players. They are saved by a small [Cloudflare Worker](https://developers.cloudflare.com/workers/) with a [D1](https://developers.cloudflare.com/d1/) database. The address of the Worker is `LeaderboardUrl` in `WildPoker.Web/wwwroot/appsettings.json`. When it's empty, the leaderboard is hidden.

You need Node.js. To try it on your computer, start it next to the web version, which then uses it by itself:

```
cd WildPoker.Leaderboard
npm install
npm run dev
```

To put changes online, sign in with `npx wrangler login` and run `npm run migrate` and `npm run deploy`.

To remove a score with a rude nickname:

```
npx wrangler d1 execute wildpoker-leaderboard --remote --command "DELETE FROM scores WHERE nickname = 'the nickname'"
```

The service refuses impossible scores, but scores are counted in the player's browser, so a skilled player can still send a fake one.
