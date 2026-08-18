using System.Collections.Generic;
using System.Linq;
using StormyTree.Features;

namespace StormyTree.Modes
{
    /// <summary>
    /// Host only modes cannot draw custom UI on a player's device unless that player also runs
    /// the mod. The workaround used here is the same one the community uses: the host renames
    /// players so a modded role is visible to everyone as a tag in front of the name, and the
    /// original names are restored when the round ends.
    /// </summary>
    public static class RoleTags
    {
        private static readonly Dictionary<byte, string> OriginalNames = new Dictionary<byte, string>();

        public static void Tag(PlayerControl player, string tag)
        {
            if (!PlayerUtils.AmHost || player == null || player.Data == null)
            {
                return;
            }

            var id = player.PlayerId;
            if (!OriginalNames.ContainsKey(id))
            {
                OriginalNames[id] = player.Data.PlayerName;
            }

            player.RpcSetName($"[{tag}] {OriginalNames[id]}");
        }

        public static void RestoreAll()
        {
            if (!PlayerUtils.AmHost)
            {
                OriginalNames.Clear();
                return;
            }

            foreach (var player in PlayerUtils.AllPlayers())
            {
                if (OriginalNames.TryGetValue(player.PlayerId, out var name))
                {
                    player.RpcSetName(name);
                }
            }

            OriginalNames.Clear();
        }

        public static PlayerControl PickRandomCrewmate(IEnumerable<PlayerControl> exclude = null)
        {
            var excluded = exclude?.Select(player => player.PlayerId).ToList() ?? new List<byte>();
            var candidates = PlayerUtils.AlivePlayers()
                .Where(player => !player.Data.Role.IsImpostor && !excluded.Contains(player.PlayerId))
                .ToList();

            if (candidates.Count == 0)
            {
                return null;
            }

            return candidates[UnityEngine.Random.Range(0, candidates.Count)];
        }
    }
}
