using System.Collections.Generic;
using StormyTree.Features;

namespace StormyTree.Modes
{
    /// <summary>
    /// Two players are linked. One dies, both die. Pairs with the lobby theme.
    /// </summary>
    public class LoversMode : GameModeBase
    {
        private readonly List<byte> _lovers = new List<byte>();

        public override string Id => "lovers";

        public override string DisplayName => "Lovers";

        public override string Description => "Two linked players share one fate.";

        public override void OnGameStart()
        {
            _lovers.Clear();

            var first = RoleTags.PickRandomCrewmate();
            if (first == null)
            {
                return;
            }

            var second = RoleTags.PickRandomCrewmate(new[] { first });
            if (second == null)
            {
                return;
            }

            _lovers.Add(first.PlayerId);
            _lovers.Add(second.PlayerId);
            RoleTags.Tag(first, "<3");
            RoleTags.Tag(second, "<3");

            PlayerUtils.Announce("Mode: Lovers. Two hearts are tied together, if one falls so does the other.");
        }

        public override void OnPlayerDied(PlayerControl victim, PlayerControl killer)
        {
            if (victim == null || !_lovers.Contains(victim.PlayerId))
            {
                return;
            }

            foreach (var player in PlayerUtils.AlivePlayers())
            {
                if (player.PlayerId == victim.PlayerId || !_lovers.Contains(player.PlayerId))
                {
                    continue;
                }

                player.MurderPlayer(player, MurderResultFlags.Succeeded);
                PlayerUtils.Announce("A heart broke and took its partner with it.");
            }
        }

        public override void OnGameEnd()
        {
            _lovers.Clear();
            RoleTags.RestoreAll();
        }
    }
}
