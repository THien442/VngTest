using System;
using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.View
{
    public sealed class Hud : MonoBehaviour
    {
        public const float Height = 150f;

        private Text title;

        public static Hud Create(RectTransform parent, float width, float topY, Action onMenu, Action onRestart)
        {
            var rt = Ui.Rect("HUD", parent);
            rt.sizeDelta = new Vector2(width, Height);
            rt.anchoredPosition = new Vector2(0f, topY - Height / 2f);
            var hud = rt.gameObject.AddComponent<Hud>();

            var menu = Ui.Button("Menu", rt, "Levels", new Vector2(220f, 100f), Palette.ButtonBlue, 40, onMenu);
            ((RectTransform)menu.transform).anchoredPosition = new Vector2(-width / 2f + 150f, 0f);
            var restart = Ui.Button("Restart", rt, "Restart", new Vector2(220f, 100f), Palette.ButtonGreen, 40, onRestart);
            ((RectTransform)restart.transform).anchoredPosition = new Vector2(width / 2f - 150f, 0f);
            var pill = Ui.Image("TitlePill", rt, Shapes.Rounded, new Color(0.2f, 0.18f, 0.35f, 0.85f), new Vector2(300f, 90f));
            hud.title = Ui.Text("Title", pill.transform, "", 52, Color.white, new Vector2(300f, 90f));
            return hud;
        }

        public void SetLevel(int number) => title.text = "Level " + number;
    }
}
