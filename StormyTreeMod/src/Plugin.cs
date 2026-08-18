using HarmonyLib;
using MelonLoader;
using StormyTree;
using StormyTree.Features;
using StormyTree.Modes;
using StormyTree.UI;

[assembly: MelonInfo(typeof(Plugin), Plugin.Name, Plugin.Version, Plugin.Author)]
[assembly: MelonGame("Innersloth", "Among Us")]

namespace StormyTree
{
    public class Plugin : MelonMod
    {
        public const string Name = "Stormy & Tree";
        public const string Version = "0.1.0";
        public const string Author = "DisneyPixarCodef";

        /// <summary>
        /// Self assigned mod GUID used to identify lobbies hosted by this mod on the
        /// official Among Us matchmakers, as described in Innersloth's modding docs.
        /// </summary>
        public const string ModGuid = "9c2f4c1e-6c1a-4d4a-9f4b-1f0f5a4c6b21";

        public static Plugin Instance { get; private set; }
        public static ModConfig Config { get; private set; }

        public override void OnInitializeMelon()
        {
            Instance = this;
            Config = ModConfig.Load();
            ModeRegistry.Initialize();
            HarmonyInstance.PatchAll(typeof(Plugin).Assembly);
            LoggerInstance.Msg($"{Name} {Version} loaded, mod guid {ModGuid}");
        }

        public override void OnUpdate()
        {
            HostTools.Update();
            LobbyTheme.Update();
            ModeRegistry.Current?.Update();
        }

        public override void OnGUI()
        {
            HostPanel.Draw();
        }

        public override void OnApplicationQuit()
        {
            Config.Save();
        }
    }

    /// <summary>
    /// The mod stamp is mandatory: Innersloth requires every modded client to be visually
    /// identifiable while playing. Do not remove this patch.
    /// </summary>
    [HarmonyPatch(typeof(ModManager), nameof(ModManager.LateUpdate))]
    public static class ModStampPatch
    {
        public static void Postfix(ModManager __instance)
        {
            __instance.ShowModStamp();
        }
    }
}
