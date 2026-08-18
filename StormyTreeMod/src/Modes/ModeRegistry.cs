using System.Collections.Generic;
using System.Linq;
using HarmonyLib;

namespace StormyTree.Modes
{
    public static class ModeRegistry
    {
        public static readonly List<IGameMode> Modes = new List<IGameMode>();

        public static IGameMode Current { get; private set; }

        public static void Initialize()
        {
            Modes.Clear();
            Modes.Add(new ClassicMode());
            Modes.Add(new SheriffMode());
            Modes.Add(new JesterMode());
            Modes.Add(new InfectionMode());
            Modes.Add(new HideAndSeekMode());
            Modes.Add(new TaskRaceMode());
            Modes.Add(new LoversMode());

            Select(Plugin.Config.ModeId);
        }

        public static void Select(string id)
        {
            Current = Modes.FirstOrDefault(mode => mode.Id == id) ?? Modes[0];
            Plugin.Config.ModeId = Current.Id;
            Plugin.Config.Save();
        }

        public static void SelectIndex(int index)
        {
            if (index < 0 || index >= Modes.Count)
            {
                return;
            }

            Select(Modes[index].Id);
        }

        public static int CurrentIndex => Current == null ? 0 : Modes.IndexOf(Current);
    }

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
    public static class GameEndHook
    {
        public static void Postfix()
        {
            ModeRegistry.Current?.OnGameEnd();
        }
    }

    [HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
    public static class GameStartHook
    {
        public static void Postfix()
        {
            if (!Features.PlayerUtils.AmHost)
            {
                return;
            }

            ModeRegistry.Current?.OnGameStart();
        }
    }

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.MurderPlayer))]
    public static class MurderHook
    {
        public static void Postfix(PlayerControl __instance, PlayerControl target)
        {
            if (!Features.PlayerUtils.AmHost)
            {
                return;
            }

            ModeRegistry.Current?.OnPlayerDied(target, __instance);
        }
    }
}
