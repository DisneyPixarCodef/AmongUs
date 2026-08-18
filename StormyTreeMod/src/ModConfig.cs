using System;
using System.Globalization;
using System.IO;
using System.Text;
using MelonLoader;

namespace StormyTree
{
    public class ModConfig
    {
        private static string FilePath => Path.Combine(MelonEnvironment.UserDataDirectory, "StormyTree.cfg");

        public bool HostAuthority = true;
        public bool PanelVisible = true;
        public string ModeId = "classic";
        public bool LobbyThemeEnabled = true;
        public string LobbyText = "Stormy and Tree Forever";
        public int HeartCount = 14;
        public byte ForcedColor = 0;
        public float UiScale = 1f;

        public static ModConfig Load()
        {
            var config = new ModConfig();
            if (!File.Exists(FilePath))
            {
                return config;
            }

            foreach (var line in File.ReadAllLines(FilePath))
            {
                var separator = line.IndexOf('=');
                if (separator <= 0)
                {
                    continue;
                }

                var key = line.Substring(0, separator).Trim();
                var value = line.Substring(separator + 1).Trim();
                config.Apply(key, value);
            }

            return config;
        }

        private void Apply(string key, string value)
        {
            switch (key)
            {
                case nameof(HostAuthority):
                    HostAuthority = ParseBool(value, HostAuthority);
                    break;
                case nameof(PanelVisible):
                    PanelVisible = ParseBool(value, PanelVisible);
                    break;
                case nameof(ModeId):
                    ModeId = value;
                    break;
                case nameof(LobbyThemeEnabled):
                    LobbyThemeEnabled = ParseBool(value, LobbyThemeEnabled);
                    break;
                case nameof(LobbyText):
                    LobbyText = value;
                    break;
                case nameof(HeartCount):
                    HeartCount = ParseInt(value, HeartCount);
                    break;
                case nameof(ForcedColor):
                    ForcedColor = (byte)Math.Max(0, Math.Min(255, ParseInt(value, ForcedColor)));
                    break;
                case nameof(UiScale):
                    UiScale = ParseFloat(value, UiScale);
                    break;
            }
        }

        public void Save()
        {
            var builder = new StringBuilder();
            builder.AppendLine($"{nameof(HostAuthority)}={HostAuthority}");
            builder.AppendLine($"{nameof(PanelVisible)}={PanelVisible}");
            builder.AppendLine($"{nameof(ModeId)}={ModeId}");
            builder.AppendLine($"{nameof(LobbyThemeEnabled)}={LobbyThemeEnabled}");
            builder.AppendLine($"{nameof(LobbyText)}={LobbyText}");
            builder.AppendLine($"{nameof(HeartCount)}={HeartCount}");
            builder.AppendLine($"{nameof(ForcedColor)}={ForcedColor}");
            builder.AppendLine($"{nameof(UiScale)}={UiScale.ToString(CultureInfo.InvariantCulture)}");

            try
            {
                File.WriteAllText(FilePath, builder.ToString());
            }
            catch (IOException error)
            {
                MelonLogger.Warning($"Could not persist config: {error.Message}");
            }
        }

        private static bool ParseBool(string value, bool fallback)
            => bool.TryParse(value, out var parsed) ? parsed : fallback;

        private static int ParseInt(string value, int fallback)
            => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : fallback;

        private static float ParseFloat(string value, float fallback)
            => float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) ? parsed : fallback;
    }
}
