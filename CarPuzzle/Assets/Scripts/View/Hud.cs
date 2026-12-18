using System;
using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.View
{
    public sealed class Hud : MonoBehaviour
    {
        private Image home, restart;

        public static Hud Create(RectTransform parent, int number, Action onMenu, Action onRestart)
        {
            var rt = Ui.Rect("HUD", parent);
            rt.sizeDelta = new Vector2(1080, 150);
            var hud = rt.gameObject.AddComponent<Hud>();
            hud.home = Ui.Button("Menu", rt, "Home", new Vector2(254, 118), Palette.ButtonBlue, 58, onMenu).image;
            hud.restart = Ui.Button("Restart", rt, "Restart", new Vector2(254, 118), Palette.ButtonGreen, 56, onRestart).image;
            hud.home.rectTransform.anchoredPosition = Vector2.left * 386;
            hud.restart.rectTransform.anchoredPosition = Vector2.right * 386;
            var pill = Ui.Image("TitlePill", rt, Shapes.Gloss, Palette.TraySlot, new Vector2(320, 118));
            Ui.Text("Title", pill.transform, "Level " + number, 60, Color.white, new Vector2(300, 106));
            return hud;
        }

        public float Layout(float width, float height, float minTouch)
        {
            bool compact = height < 1250;
            float scale = Mathf.Min(width / 1080, height / 1390);
            float h = Mathf.Max((compact ? 122 : 150) * scale, minTouch);
            float margin = compact ? 5 : 12;
            var rt = (RectTransform)transform;
            rt.localScale = Vector3.one * scale;
            rt.anchoredPosition = Vector2.up * (height / 2 - h / 2 - margin);
            float pad = Mathf.Min(0, (118 - minTouch / scale) / 2);
            home.raycastPadding = restart.raycastPadding = new Vector4(0, pad, 0, pad);
            return h + 2 * margin;
        }
    }
}
