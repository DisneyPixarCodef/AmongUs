using System.Linq;
using StormyTree.Features;
using StormyTree.Modes;
using UnityEngine;

namespace StormyTree.UI
{
    /// <summary>
    /// Touch friendly IMGUI panel. IMGUI is used because it needs no bundled assets and works
    /// on top of the game on Android, where screen space is tight and fingers are not cursors.
    /// </summary>
    public static class HostPanel
    {
        private const float BaseWidth = 420f;

        private static Rect _window = new Rect(20f, 20f, BaseWidth, 520f);
        private static Vector2 _scroll;
        private static Tab _tab = Tab.Modes;
        private static bool _stylesReady;
        private static GUIStyle _button;
        private static GUIStyle _label;
        private static GUIStyle _title;

        private enum Tab
        {
            Modes,
            Players,
            Lobby,
        }

        public static void Draw()
        {
            if (PlayerControl.LocalPlayer == null)
            {
                return;
            }

            EnsureStyles();

            var scale = Mathf.Max(1f, Screen.width / 1280f) * Plugin.Config.UiScale;
            var matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            if (!Plugin.Config.PanelVisible)
            {
                if (GUI.Button(new Rect(20f, 20f, 140f, 56f), "S&T", _button))
                {
                    Plugin.Config.PanelVisible = true;
                }

                GUI.matrix = matrix;
                return;
            }

            _window = GUI.Window(0x57544D44, _window, (GUI.WindowFunction)DrawWindow, "Stormy & Tree");
            GUI.matrix = matrix;
        }

        private static void EnsureStyles()
        {
            if (_stylesReady)
            {
                return;
            }

            _button = new GUIStyle(GUI.skin.button) { fontSize = 20, fixedHeight = 52f };
            _label = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true };
            _title = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            _stylesReady = true;
        }

        private static void DrawWindow(int id)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Modes", _button))
            {
                _tab = Tab.Modes;
            }

            if (GUILayout.Button("Players", _button))
            {
                _tab = Tab.Players;
            }

            if (GUILayout.Button("Lobby", _button))
            {
                _tab = Tab.Lobby;
            }

            if (GUILayout.Button("X", _button, GUILayout.Width(56f)))
            {
                Plugin.Config.PanelVisible = false;
                Plugin.Config.Save();
            }

            GUILayout.EndHorizontal();

            if (!PlayerUtils.AmHost)
            {
                GUILayout.Label("You are not the host. Host tools are disabled.", _label);
            }

            _scroll = GUILayout.BeginScrollView(_scroll);
            switch (_tab)
            {
                case Tab.Modes:
                    DrawModes();
                    break;
                case Tab.Players:
                    DrawPlayers();
                    break;
                case Tab.Lobby:
                    DrawLobby();
                    break;
            }

            GUILayout.EndScrollView();
            GUI.DragWindow(new Rect(0f, 0f, 10000f, 40f));
        }

        private static void DrawModes()
        {
            GUILayout.Label("Game mode (host only)", _title);

            foreach (var mode in ModeRegistry.Modes)
            {
                var selected = ModeRegistry.Current != null && ModeRegistry.Current.Id == mode.Id;
                var prefix = selected ? "> " : string.Empty;

                if (GUILayout.Button($"{prefix}{mode.DisplayName}", _button))
                {
                    ModeRegistry.Select(mode.Id);
                }

                GUILayout.Label(mode.Description, _label);
            }

            GUILayout.Space(12f);
            var authority = GUILayout.Toggle(Plugin.Config.HostAuthority, " Host authority mode (+25)", _label);
            if (authority != Plugin.Config.HostAuthority)
            {
                Plugin.Config.HostAuthority = authority;
                Plugin.Config.Save();
            }

            GUILayout.Label(
                "Host authority has to be on before you create the lobby, otherwise the server keeps "
                + "authority and custom rules will be rejected.",
                _label);
        }

        private static void DrawPlayers()
        {
            GUILayout.Label("One tap colours", _title);
            DrawPalette();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Set everyone", _button))
            {
                HostTools.SetAllColors(Plugin.Config.ForcedColor);
            }

            if (GUILayout.Button("Shuffle", _button))
            {
                HostTools.RandomizeAllColors();
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label("Players", _title);

            foreach (var player in PlayerUtils.AllPlayers().ToList())
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(player.Data.PlayerName, _label, GUILayout.Width(160f));

                if (GUILayout.Button("Colour", _button))
                {
                    HostTools.SetColor(player, Plugin.Config.ForcedColor);
                }

                if (!player.AmOwner)
                {
                    if (GUILayout.Button("Kick", _button))
                    {
                        HostTools.Kick(player);
                    }

                    if (GUILayout.Button("Ban", _button))
                    {
                        HostTools.Ban(player);
                    }
                }

                GUILayout.EndHorizontal();
            }
        }

        private static void DrawPalette()
        {
            var colors = PlayerUtils.ColorCount;
            const int perRow = 6;

            for (var start = 0; start < colors; start += perRow)
            {
                GUILayout.BeginHorizontal();
                for (var offset = 0; offset < perRow && start + offset < colors; offset++)
                {
                    var color = (byte)(start + offset);
                    var previous = GUI.backgroundColor;
                    GUI.backgroundColor = Palette.PlayerColors[color];

                    var label = Plugin.Config.ForcedColor == color ? "o" : " ";
                    if (GUILayout.Button(label, _button, GUILayout.Height(48f)))
                    {
                        Plugin.Config.ForcedColor = color;
                        Plugin.Config.Save();
                    }

                    GUI.backgroundColor = previous;
                }

                GUILayout.EndHorizontal();
            }
        }

        private static void DrawLobby()
        {
            GUILayout.Label("Lobby decoration (local only)", _title);

            var enabled = GUILayout.Toggle(Plugin.Config.LobbyThemeEnabled, " Decorated lobby", _label);
            if (enabled != Plugin.Config.LobbyThemeEnabled)
            {
                Plugin.Config.LobbyThemeEnabled = enabled;
                Plugin.Config.Save();
            }

            GUILayout.Label("Banner text", _label);
            var text = GUILayout.TextField(Plugin.Config.LobbyText, _label, GUILayout.Height(48f));
            if (text != Plugin.Config.LobbyText)
            {
                Plugin.Config.LobbyText = text;
                Plugin.Config.Save();
            }

            GUILayout.Label($"Hearts: {Plugin.Config.HeartCount}", _label);
            var hearts = Mathf.RoundToInt(GUILayout.HorizontalSlider(Plugin.Config.HeartCount, 0f, 40f, GUILayout.Height(40f)));
            if (hearts != Plugin.Config.HeartCount)
            {
                Plugin.Config.HeartCount = hearts;
                Plugin.Config.Save();
            }

            GUILayout.Space(12f);
            GUILayout.Label($"UI scale: {Plugin.Config.UiScale:0.0}", _label);
            var uiScale = GUILayout.HorizontalSlider(Plugin.Config.UiScale, 0.7f, 2f, GUILayout.Height(40f));
            if (!Mathf.Approximately(uiScale, Plugin.Config.UiScale))
            {
                Plugin.Config.UiScale = uiScale;
            }
        }
    }
}
