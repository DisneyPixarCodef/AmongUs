using StormyTree.Features;

namespace StormyTree.Modes
{
    /// <summary>Vanilla rules. Host tools and the lobby theme still work.</summary>
    public class ClassicMode : GameModeBase
    {
        public override string Id => "classic";

        public override string DisplayName => "Classic";

        public override string Description => "Normal Among Us rules, nothing is changed.";

        public override void OnGameStart()
        {
            PlayerUtils.Announce("Mode: Classic");
        }
    }
}
