namespace StormyTree.Modes
{
    /// <summary>
    /// A host only game mode. Only the host runs this code, so every rule has to be expressed
    /// through things the host is allowed to drive in host authority mode: role assignment,
    /// game options, kill cooldowns, chat announcements and player state.
    /// </summary>
    public interface IGameMode
    {
        string Id { get; }

        string DisplayName { get; }

        string Description { get; }

        /// <summary>Called once when the host starts a round, before roles are handed out.</summary>
        void OnGameStart();

        /// <summary>Called every frame while a round is running.</summary>
        void Update();

        /// <summary>Called when a player dies so modes can react (infection, win checks).</summary>
        void OnPlayerDied(PlayerControl victim, PlayerControl killer);

        /// <summary>Called once when the round ends.</summary>
        void OnGameEnd();
    }

    public abstract class GameModeBase : IGameMode
    {
        public abstract string Id { get; }

        public abstract string DisplayName { get; }

        public abstract string Description { get; }

        public virtual void OnGameStart()
        {
        }

        public virtual void Update()
        {
        }

        public virtual void OnPlayerDied(PlayerControl victim, PlayerControl killer)
        {
        }

        public virtual void OnGameEnd()
        {
        }
    }
}
