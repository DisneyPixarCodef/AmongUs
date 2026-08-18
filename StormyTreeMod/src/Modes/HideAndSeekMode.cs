using StormyTree.Features;
using UnityEngine;

namespace StormyTree.Modes
{
    /// <summary>
    /// Task focused hide and seek: the seeker is blind for a head start, meetings are off and
    /// the crew has to finish tasks before being caught. Option changes are pushed by the host,
    /// so unmodded players get the same settings.
    /// </summary>
    public class HideAndSeekMode : GameModeBase
    {
        private const float HeadStartSeconds = 20f;

        private float _headStart;
        private bool _released;

        public override string Id => "hide-and-seek";

        public override string DisplayName => "Hide and Seek";

        public override string Description => "Seeker gets a countdown, crew hides and finishes tasks.";

        public override void OnGameStart()
        {
            _headStart = HeadStartSeconds;
            _released = false;

            var options = GameOptionsManager.Instance.CurrentGameOptions;
            options.SetFloat(FloatOptionNames.KillCooldown, HeadStartSeconds);
            options.SetFloat(FloatOptionNames.CrewLightMod, 3f);
            options.SetFloat(FloatOptionNames.ImpostorLightMod, 0.25f);
            options.SetInt(Int32OptionNames.NumEmergencyMeetings, 0);
            GameManager.Instance.LogicOptions.SyncOptions();

            PlayerUtils.Announce($"Mode: Hide and Seek. Hide, the seeker is released in {HeadStartSeconds:0} seconds.");
        }

        public override void Update()
        {
            if (_released || !PlayerUtils.AmHost || ShipStatus.Instance == null)
            {
                return;
            }

            _headStart -= Time.deltaTime;
            if (_headStart > 0f)
            {
                return;
            }

            _released = true;

            var options = GameOptionsManager.Instance.CurrentGameOptions;
            options.SetFloat(FloatOptionNames.ImpostorLightMod, 1.5f);
            GameManager.Instance.LogicOptions.SyncOptions();

            PlayerUtils.Announce("The seeker is loose. Run.");
        }
    }
}
