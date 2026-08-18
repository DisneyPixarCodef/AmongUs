# Stormy & Tree - Among Us host mod for Android

A host only mod for Among Us on Android: seven game modes, one tap host tools (recolour
everyone, kick, ban) and an optional decorated lobby with a custom banner and floating hearts.

This mod is not affiliated with Among Us or Innersloth LLC, and the content contained therein is
not endorsed or otherwise sponsored by Innersloth LLC. Portions of the materials contained herein
are property of Innersloth LLC. (c) Innersloth LLC.

## Status

The source is complete but **it has not been compiled or played yet**. A MelonLoader mod links
against the game's own classes, which only exist inside the Among Us APK, so the build in
`scripts/build.sh` needs the interop assemblies from your device (see below). Expect small API
name fixes on first compile - Among Us renames things between versions.

## Playing by Innersloth's rules

Innersloth allows mods, including on the official servers, under their
[mod policy](https://www.innersloth.com/among-us-mod-policy/) and their
[modding information](https://github.com/Innersloth-LLC/AmongUsModdingInformation). What this mod
does to stay inside it:

- **Mod stamp is always on** (`ModStampPatch`) so everyone can see the game is modded.
- **Host authority registration**: the client protocol version gets `+25`, which is the documented
  way for a host only mod to take gameplay authority for its lobby.
- **Public lobbies are blocked** while the mod is active, so nobody is dropped into modified rules
  without choosing to join you.
- No base game files are distributed here, only the mod source.

What is still on you: don't use the host tools to harass people. Colour changing and kicking exist
to run games for your friends. Innersloth bans for mods that disrupt other players.

## Game modes

| Mode | What it does |
| --- | --- |
| Classic | Vanilla rules, host tools and theme still available |
| Sheriff | One crewmate can shoot, shooting an innocent kills the sheriff too |
| Jester | A hidden jester wins if the crew ejects them |
| Infection | Killed players come back as impostors until nobody is left |
| Hide and Seek | Seeker is blind for a head start, no meetings, crew hides and does tasks |
| Task Race | No impostors, first player to finish every task wins |
| Lovers | Two players are linked, one dies and both die |

Because this is host only, custom roles are announced through chat and name tags rather than a
private role screen - that is the trade off for letting friends join without installing anything.

## Lobby decoration

Banner text (default `Stormy and Tree Forever`), heart count and UI scale live in the Lobby tab.
The decoration is local only and can be switched off for a plain lobby.

## Install

1. Patch your own Among Us install with [LemonLoader](https://github.com/LemonLoader/LemonLoader)
   (MelonLoader for Android) and launch it once.
2. `scripts/pull-game-libs.sh` - copies the generated interop assemblies into `libs/`.
3. `scripts/build.sh` - produces `build/StormyTree.dll`.
4. `scripts/install.sh` - pushes the mod and restarts the game.

See [docs/BUILDING.md](docs/BUILDING.md) for details and troubleshooting.

## In game

Tap the `S&T` button in the corner to open the panel.

- **Modes** - pick one of the seven modes, toggle host authority (must be on *before* you create
  the lobby).
- **Players** - pick a colour, then `Set everyone`, `Shuffle`, or per player `Colour` / `Kick` /
  `Ban`. Actions are queued with a short delay so the server rate limit is respected.
- **Lobby** - banner text, hearts, UI scale.
