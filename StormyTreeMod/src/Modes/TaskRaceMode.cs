using System.Linq;
using StormyTree.Features;

namespace StormyTree.Modes
{
    /// <summary>
    /// No impostors, no sabotage: the first player to finish every task wins. The host polls
    /// task progress because unmodded clients cannot report anything custom.
    /// </summary>
    public class TaskRaceMode : GameModeBase
    {
        private bool _finished;

        public override string Id => "task-race";

        public override string DisplayName => "Task Race";

        public override string Description => "Everyone is a crewmate, first to finish all tasks wins.";

        public override void OnGameStart()
        {
            _finished = false;

            foreach (var player in PlayerUtils.AllPlayers())
            {
                if (player.Data.Role.IsImpostor)
                {
                    PlayerUtils.SetRole(player, RoleTypes.Crewmate);
                }
            }

            PlayerUtils.Announce("Mode: Task Race. No impostors, first one done wins.");
        }

        public override void Update()
        {
            if (_finished || !PlayerUtils.AmHost || ShipStatus.Instance == null)
            {
                return;
            }

            foreach (var player in PlayerUtils.AllPlayers())
            {
                var tasks = player.Data.Tasks;
                if (tasks == null || tasks.Count == 0)
                {
                    continue;
                }

                if (!tasks.ToArray().All(task => task.Complete))
                {
                    continue;
                }

                _finished = true;
                PlayerUtils.Announce($"{player.Data.PlayerName} finished every task and wins the race!");
                GameManager.Instance.RpcEndGame(GameOverReason.HumansByTask, false);
                return;
            }
        }
    }
}
