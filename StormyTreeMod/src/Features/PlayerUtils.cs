using System.Collections.Generic;
using MelonLoader;

namespace StormyTree.Features
{
    public static class PlayerUtils
    {
        public static bool AmHost => AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost;

        public static PlayerControl Local => PlayerControl.LocalPlayer;

        public static IEnumerable<PlayerControl> AllPlayers()
        {
            if (PlayerControl.AllPlayerControls == null)
            {
                yield break;
            }

            for (var index = 0; index < PlayerControl.AllPlayerControls.Count; index++)
            {
                var player = PlayerControl.AllPlayerControls[index];
                if (player != null && player.Data != null && !player.Data.Disconnected)
                {
                    yield return player;
                }
            }
        }

        public static IEnumerable<PlayerControl> AlivePlayers()
        {
            foreach (var player in AllPlayers())
            {
                if (!player.Data.IsDead)
                {
                    yield return player;
                }
            }
        }

        public static int ColorCount => Palette.PlayerColors != null ? Palette.PlayerColors.Length : 18;

        public static void Announce(string message)
        {
            if (Local == null)
            {
                return;
            }

            Local.RpcSendChat(message);
        }

        public static void SetRole(PlayerControl player, RoleTypes role)
        {
            if (!AmHost || player == null)
            {
                return;
            }

            player.RpcSetRole(role);
        }

        public static void Log(string message) => MelonLogger.Msg(message);
    }
}
