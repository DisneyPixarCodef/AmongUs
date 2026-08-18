using StormyTree.Features;

namespace StormyTree.Modes
{
    /// <summary>
    /// One crewmate gets a gun. Because the kill button itself is client side, the sheriff is
    /// given the impostor role so the button appears, and the host enforces the crew loyalty:
    /// shooting an innocent kills the sheriff too, and the sheriff never counts for an
    /// impostor victory.
    /// </summary>
    public class SheriffMode : GameModeBase
    {
        public override string Id => "sheriff";

        public override string DisplayName => "Sheriff";

        public override string Description => "A crewmate can shoot. Shoot a crewmate and you die with them.";

        public static byte SheriffId { get; private set; } = byte.MaxValue;

        public static bool IsSheriff(PlayerControl player) => player != null && player.PlayerId == SheriffId;

        public override void OnGameStart()
        {
            var sheriff = RoleTags.PickRandomCrewmate();
            if (sheriff == null)
            {
                PlayerUtils.Announce("Mode: Sheriff (no eligible crewmate, playing classic)");
                return;
            }

            SheriffId = sheriff.PlayerId;
            PlayerUtils.SetRole(sheriff, RoleTypes.Impostor);
            RoleTags.Tag(sheriff, "SHERIFF");
            PlayerUtils.Announce($"Mode: Sheriff. {sheriff.Data.PlayerName} carries the gun and still wins with the crew.");
        }

        public override void OnPlayerDied(PlayerControl victim, PlayerControl killer)
        {
            if (!IsSheriff(killer) || victim == null || victim.Data == null)
            {
                return;
            }

            if (!victim.Data.Role.IsImpostor)
            {
                killer.MurderPlayer(killer, MurderResultFlags.Succeeded);
                PlayerUtils.Announce("The sheriff shot an innocent and paid for it.");
            }
        }

        public override void OnGameEnd()
        {
            SheriffId = byte.MaxValue;
            RoleTags.RestoreAll();
        }
    }
}
