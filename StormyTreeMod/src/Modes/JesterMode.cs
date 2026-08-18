using HarmonyLib;
using StormyTree.Features;

namespace StormyTree.Modes
{
    /// <summary>
    /// One crewmate secretly wants to be voted out. The host watches the ejection and calls the
    /// jester win in chat, then ends the round.
    /// </summary>
    public class JesterMode : GameModeBase
    {
        public override string Id => "jester";

        public override string DisplayName => "Jester";

        public override string Description => "A hidden jester wins if the crew votes them out.";

        public static byte JesterId { get; private set; } = byte.MaxValue;

        public override void OnGameStart()
        {
            var jester = RoleTags.PickRandomCrewmate();
            if (jester == null)
            {
                PlayerUtils.Announce("Mode: Jester (no eligible crewmate, playing classic)");
                return;
            }

            JesterId = jester.PlayerId;
            PlayerUtils.Announce("Mode: Jester. One of you only wants to be ejected. Vote carefully.");
        }

        public override void OnGameEnd()
        {
            JesterId = byte.MaxValue;
            RoleTags.RestoreAll();
        }
    }

    [HarmonyPatch(typeof(ExileController), nameof(ExileController.Begin))]
    public static class JesterExilePatch
    {
        public static void Postfix(ExileController __instance)
        {
            if (!PlayerUtils.AmHost || !(ModeRegistry.Current is JesterMode))
            {
                return;
            }

            var exiled = __instance.initData?.networkedPlayer;
            if (exiled == null || exiled.PlayerId != JesterMode.JesterId)
            {
                return;
            }

            PlayerUtils.Announce($"{exiled.PlayerName} was the JESTER and wins the round!");
            GameManager.Instance.RpcEndGame(GameOverReason.ImpostorsByVote, false);
        }
    }
}
