using HarmonyLib;
using MelonLoader;

namespace StormyTree
{
    /// <summary>
    /// Host authority registration.
    ///
    /// Innersloth's modding documentation states that adding 25 to the client's int32
    /// protocol version puts the hosted lobby into "host authority mode", where gameplay
    /// state that is normally validated server side is handed to the host instead. That is
    /// what makes host only mods (custom roles, forced colors, mode rules) possible on the
    /// official servers without every player installing the mod.
    ///
    /// Limitations documented by Innersloth:
    ///   - user data and player protections stay server authoritative
    ///   - anti cheat is relaxed but not disabled
    ///   - rate limiting still applies
    /// </summary>
    public static class ModRegistration
    {
        public const int HostAuthorityOffset = 25;

        public static bool Enabled => Plugin.Config.HostAuthority;
    }

    [HarmonyPatch(typeof(Constants), nameof(Constants.GetBroadcastVersion))]
    public static class BroadcastVersionPatch
    {
        public static void Postfix(ref int __result)
        {
            if (!ModRegistration.Enabled)
            {
                return;
            }

            __result += ModRegistration.HostAuthorityOffset;
        }
    }

    /// <summary>
    /// Modded lobbies must never be pushed into the public quick match pool, both because
    /// Innersloth excludes them and because players who did not opt in should not be
    /// dropped into modified rules.
    /// </summary>
    [HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.Update))]
    public static class PrivateLobbyPatch
    {
        public static void Postfix(GameStartManager __instance)
        {
            if (!ModRegistration.Enabled || !AmongUsClient.Instance.AmHost)
            {
                return;
            }

            if (GameStartManager.InstanceExists && __instance.privatePublicText != null)
            {
                __instance.privatePublicText.text = "PRIVATE (MODDED)";
            }
        }
    }

    [HarmonyPatch(typeof(MakePublicButton), nameof(MakePublicButton.SetPublic))]
    public static class BlockPublicLobbyPatch
    {
        public static bool Prefix(bool isPublic)
        {
            if (!ModRegistration.Enabled || !isPublic)
            {
                return true;
            }

            MelonLogger.Msg("Refused to make a modded lobby public.");
            return false;
        }
    }
}
