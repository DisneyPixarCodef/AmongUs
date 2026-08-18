using System;
using System.Collections.Generic;
using MelonLoader;
using UnityEngine;

namespace StormyTree.Features
{
    /// <summary>
    /// Host side conveniences: recolouring the lobby with one tap and one tap kick/ban.
    ///
    /// Kicking and banning are ordinary host powers that vanilla Among Us already exposes,
    /// this only removes the menu digging. Colour changes rely on host authority mode and
    /// therefore only work in a lobby hosted by this mod.
    /// </summary>
    public static class HostTools
    {
        private const float ActionCooldown = 0.35f;

        private static float _cooldown;
        private static readonly Queue<Action> Pending = new Queue<Action>();

        public static void Update()
        {
            if (_cooldown > 0f)
            {
                _cooldown -= Time.deltaTime;
                return;
            }

            if (Pending.Count == 0)
            {
                return;
            }

            var action = Pending.Dequeue();
            _cooldown = ActionCooldown;

            try
            {
                action();
            }
            catch (Exception error)
            {
                MelonLogger.Warning($"Host action failed: {error.Message}");
            }
        }

        /// <summary>Queue work so bursts of taps stay inside the server rate limits.</summary>
        private static void Enqueue(Action action) => Pending.Enqueue(action);

        public static void SetColor(PlayerControl player, byte color)
        {
            if (!PlayerUtils.AmHost || player == null)
            {
                return;
            }

            Enqueue(() => player.RpcSetColor(color));
        }

        public static void SetAllColors(byte color)
        {
            if (!PlayerUtils.AmHost)
            {
                return;
            }

            foreach (var player in PlayerUtils.AllPlayers())
            {
                var target = player;
                Enqueue(() => target.RpcSetColor(color));
            }
        }

        public static void RandomizeAllColors()
        {
            if (!PlayerUtils.AmHost)
            {
                return;
            }

            var available = new List<byte>();
            for (byte color = 0; color < PlayerUtils.ColorCount; color++)
            {
                available.Add(color);
            }

            foreach (var player in PlayerUtils.AllPlayers())
            {
                if (available.Count == 0)
                {
                    break;
                }

                var index = UnityEngine.Random.Range(0, available.Count);
                var color = available[index];
                available.RemoveAt(index);

                var target = player;
                Enqueue(() => target.RpcSetColor(color));
            }
        }

        public static void Kick(PlayerControl player) => Remove(player, ban: false);

        public static void Ban(PlayerControl player) => Remove(player, ban: true);

        private static void Remove(PlayerControl player, bool ban)
        {
            if (!PlayerUtils.AmHost || player == null || player.Data == null)
            {
                return;
            }

            if (player.AmOwner)
            {
                MelonLogger.Warning("Refusing to kick the host.");
                return;
            }

            var clientId = player.Data.ClientId;
            Enqueue(() => AmongUsClient.Instance.KickPlayer(clientId, ban));
        }
    }
}
