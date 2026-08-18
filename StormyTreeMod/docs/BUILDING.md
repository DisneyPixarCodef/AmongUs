# Building

## Why the game files are needed

Among Us on Android is a Unity IL2CPP build. MelonLoader generates managed proxy assemblies
(`Assembly-CSharp.dll` and friends) from the game binary at first launch, and mod code compiles
against those. They are game files, so they are not committed here and cannot be shipped to you -
they have to come off your own install.

## Steps

1. **Patch the game.** Install [LemonLoader](https://github.com/LemonLoader/LemonLoader), point it
   at your Among Us install, let it patch, then start Among Us once and wait until the main menu
   appears. First launch is slow because that is when the assemblies are generated.
2. **Pull the assemblies.**
   ```bash
   ./scripts/pull-game-libs.sh          # uses adb, override with PACKAGE=...
   ```
   The script tries the layouts MelonLoader has used on Android; if none matches, look under
   `/sdcard/Android/data/com.innersloth.spacemafia/files` on the device and copy the folder that
   contains `Assembly-CSharp.dll` into `libs/` by hand.
3. **Build.**
   ```bash
   ./scripts/build.sh                   # or: dotnet build src/StormyTree.csproj -c Release
   ```
4. **Install.**
   ```bash
   ./scripts/install.sh
   adb logcat -s MelonLoader            # mod log
   ```

## Expected first build errors

Among Us renames and reshapes API between versions. The likely spots:

- `PlayerControl.RpcSetColor` / `RpcSetName` / `RpcSetRole` signatures.
- `AmongUsClient.KickPlayer(int clientId, bool ban)`.
- `GameManager.Instance.RpcEndGame(GameOverReason, bool)` versus `ShipStatus` helpers.
- Option setters on `GameOptionsManager.Instance.CurrentGameOptions`.
- `MurderResultFlags` only exists on newer builds; older ones take `MurderPlayer(PlayerControl)`.

Open the pulled `Assembly-CSharp.dll` in ILSpy or dnSpy to confirm the signature for your version.

## Package name

`com.innersloth.spacemafia` is the Play Store package for Among Us. Override it if your install
differs:

```bash
PACKAGE=your.package ./scripts/pull-game-libs.sh
```
