using System.Linq;
using StormyTree.Features;

namespace StormyTree.Modes
{
    /// <summary>
    /// Everyone the impostors kill comes back as an impostor. The round is over once nobody is
    /// left uninfected, which the host announces and calls.
    /// </summary>
    public class InfectionMode : GameModeBase
    {
        public override string Id => "infection";

        public override string DisplayName => "Infection";

        public override string Description => "Victims respawn as impostors until the crew is gone.";

        public override void OnGameStart()
        {
            PlayerUtils.Announce("Mode: Infection. Getting killed turns you into an impostor.");
        }

        public override void OnPlayerDied(PlayerControl victim, PlayerControl killer)
        {
            if (victim == null || victim.Data == null || victim.Data.Role.IsImpostor)
            {
                return;
            }

            victim.RpcRevive();
            victim.NetTransform.RpcSnapTo(killer.transform.position);
            PlayerUtils.SetRole(victim, RoleTypes.Impostor);
            RoleTags.Tag(victim, "INFECTED");
            PlayerUtils.Announce($"{victim.Data.PlayerName} was infected.");

            var healthy = PlayerUtils.AlivePlayers().Count(player => !player.Data.Role.IsImpostor);
            if (healthy == 0)
            {
                PlayerUtils.Announce("Everyone is infected.");
                GameManager.Instance.RpcEndGame(GameOverReason.ImpostorsByKill, false);
            }
        }

        public override void OnGameEnd()
        {
            RoleTags.RestoreAll();
        }
    }
}
