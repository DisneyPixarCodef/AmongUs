# Stormy & Tree — free Among Us server

A private Among Us server (based on [Impostor](https://github.com/Impostor/Impostor)) plus a
server-side plugin that adds 7 game modes and one-line host controls for colours, kicks and bans.

**Everyone joins with the normal, unmodified Among Us app** — no APK patching, no MelonLoader, no
modded client. The only thing players change is one small `regionInfo.json` file that tells the game
which server to connect to. Android, PC and console-free: works on Android and Windows/Steam.

Verified so far: the plugin compiles and loads into a real Impostor server (all 7 modes registered,
listeners and the rainbow ticker start). It has **not** been played through with real clients yet.

## What you get

Host commands (typed in chat, lobby or meeting — only the lobby host can use them):

| Command | Effect |
| --- | --- |
| `/mode <name>` | Pick one of the 7 modes |
| `/colorall <colour>` | Recolour *every* player at once |
| `/color <player> <colour>` | Recolour one player |
| `/shuffle` | Random colour for everyone |
| `/kick <player>` / `/ban <player>` | Kick or ban instantly |
| `/theme [off]` | Hearts + "Stormy and Tree Forever" lobby, or a plain lobby |
| `/lobby <text>` | Change the lobby text |
| `/hearts` | Spam a line of hearts |

Everyone can use `/help`, `/modes`, `/players` (numbered list — you can target players by number
instead of typing names) and, in Sheriff mode, `/shoot <player>`.

## The 7 modes

1. **Classic** — vanilla.
2. **Sheriff** — one crewmate secretly gets a gun and shoots in meetings with `/shoot`; shooting a
   crewmate kills the sheriff instead.
3. **Jester** — one player secretly wins if the crew votes them out.
4. **Lovers** — two linked players; if one dies the other dies too.
5. **Task Race** — first crewmate to finish all tasks wins the round for the crew.
6. **Anonymous** — everyone renamed "Player 1..n" and recoloured randomly at game start (names
   restored when the game ends).
7. **Rainbow** — everyone's colour reshuffles every 6 seconds.

Roles are told to players by private server chat, so they appear in the first meeting.

## Run it

You need Docker and a machine your friends can reach: your own PC (LAN or with port 22023
forwarded), or any free-tier VPS (Oracle Cloud Always Free, Google Cloud e2-micro, etc.).
Nothing here costs money, but hosting is your choice of box — there is no public server included.

```bash
./scripts/build-plugin.sh          # builds plugins/StormyTree.Server.dll (needs .NET 8 SDK)
PUBLIC_IP=<your ip> docker compose up -d
```

Open TCP **and** UDP port 22023 in your firewall/router.

## Point the game at it

```bash
./scripts/regioninfo.sh <your ip> "Stormy and Tree"
```

Android: copy the generated `regionInfo.json` to
`/sdcard/Android/data/com.innersloth.spacemafia/files/regionInfo.json`
(file manager or `adb push`). Restart Among Us → Online → the region picker now shows
"Stormy and Tree". Windows: `%USERPROFILE%\AppData\LocalLow\Innersloth\Among Us\regionInfo.json`.

## Notes / limits

- The lobby text shows as the server-side lobby display name and as chat; the server cannot draw
  new graphics inside an unmodified client, so "hearts in the lobby" are hearts in chat and in the
  lobby name, not floating sprites. Floating sprites need the client mod (`../StormyTreeMod`).
- Free chat is a client-side Innersloth age/safety setting; a private server does not unlock it and
  this plugin does not try to bypass it.
- This is your own private server, unrelated to Innersloth's official servers — accounts, cosmetics
  and matchmaking there are unaffected.
