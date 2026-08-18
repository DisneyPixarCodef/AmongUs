using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace StormyTree.Features
{
    /// <summary>
    /// Purely local lobby decoration: a banner plus drifting hearts. Innersloth's mod policy
    /// classifies local appearance changes as not requiring registration, and nothing here is
    /// networked, so a plain lobby is one toggle away.
    /// </summary>
    public static class LobbyTheme
    {
        private const string BannerName = "StormyTreeBanner";

        private static TextMeshPro _banner;
        private static readonly List<Heart> Hearts = new List<Heart>();

        private class Heart
        {
            public TextMeshPro Label;
            public float Speed;
            public float Sway;
            public float Phase;
            public float BaseX;
        }

        public static void Update()
        {
            var config = Plugin.Config;
            var inLobby = LobbyBehaviour.Instance != null && ShipStatus.Instance == null;

            if (!inLobby || !config.LobbyThemeEnabled)
            {
                Clear();
                return;
            }

            EnsureBanner(config.LobbyText);
            EnsureHearts(config.HeartCount);
            AnimateHearts();
        }

        private static void EnsureBanner(string text)
        {
            if (_banner == null)
            {
                var holder = new GameObject(BannerName);
                holder.transform.position = new Vector3(0f, 2.4f, -20f);
                _banner = holder.AddComponent<TextMeshPro>();
                _banner.alignment = TextAlignmentOptions.Center;
                _banner.fontSize = 4.2f;
                _banner.fontStyle = FontStyles.Bold;
                _banner.enableWordWrapping = false;
            }

            if (_banner.text != text)
            {
                _banner.text = text;
            }

            var pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 1.6f);
            _banner.color = Color.Lerp(new Color(1f, 0.45f, 0.65f), new Color(1f, 0.85f, 0.95f), pulse);
        }

        private static void EnsureHearts(int count)
        {
            count = Mathf.Clamp(count, 0, 40);

            while (Hearts.Count > count)
            {
                var last = Hearts[Hearts.Count - 1];
                Hearts.RemoveAt(Hearts.Count - 1);
                if (last.Label != null)
                {
                    Object.Destroy(last.Label.gameObject);
                }
            }

            while (Hearts.Count < count)
            {
                Hearts.Add(CreateHeart());
            }
        }

        private static Heart CreateHeart()
        {
            var holder = new GameObject("StormyTreeHeart");
            var label = holder.AddComponent<TextMeshPro>();
            label.text = "<3";
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = Random.Range(2.2f, 3.6f);
            label.color = new Color(1f, Random.Range(0.3f, 0.6f), Random.Range(0.55f, 0.8f));

            var baseX = Random.Range(-5.5f, 5.5f);
            holder.transform.position = new Vector3(baseX, Random.Range(-3.5f, 2.5f), -20f);

            return new Heart
            {
                Label = label,
                Speed = Random.Range(0.35f, 0.9f),
                Sway = Random.Range(0.2f, 0.7f),
                Phase = Random.Range(0f, Mathf.PI * 2f),
                BaseX = baseX,
            };
        }

        private static void AnimateHearts()
        {
            foreach (var heart in Hearts)
            {
                if (heart.Label == null)
                {
                    continue;
                }

                var transform = heart.Label.transform;
                var position = transform.position;
                position.y += heart.Speed * Time.deltaTime;

                if (position.y > 3.2f)
                {
                    position.y = -3.6f;
                }

                position.x = heart.BaseX + Mathf.Sin(Time.time * heart.Sway + heart.Phase) * 0.6f;
                transform.position = position;
            }
        }

        private static void Clear()
        {
            if (_banner != null)
            {
                Object.Destroy(_banner.gameObject);
                _banner = null;
            }

            foreach (var heart in Hearts)
            {
                if (heart.Label != null)
                {
                    Object.Destroy(heart.Label.gameObject);
                }
            }

            Hearts.Clear();
        }
    }
}
