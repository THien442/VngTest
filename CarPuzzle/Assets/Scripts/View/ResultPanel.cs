using System;
using UnityEngine;

namespace CarMatch.View
{
    public static class ResultPanel
    {
        public static GameObject ShowWin(RectTransform parent, int levelNumber, bool hasNext, Action onNext, Action onMenu) =>
            Build(parent, levelNumber, "Level Complete!", new Color(1f, 0.9f, 0.3f),
                  hasNext ? "Next Level" : "All Levels Done", hasNext ? onNext : onMenu, onMenu);

        public static GameObject ShowLose(RectTransform parent, int levelNumber, Action onRetry, Action onMenu) =>
            Build(parent, levelNumber, "Out of Space!", new Color(1f, 0.45f, 0.4f), "Try Again", onRetry, onMenu);

        private static GameObject Build(RectTransform parent, int levelNumber, string message, Color messageColor,
                                        string mainLabel, Action onMain, Action onMenu)
        {
            var dim = Ui.Image("ResultPanel", parent, null, Palette.Dim, Vector2.zero);
            dim.raycastTarget = true;
            Ui.Stretch(dim.rectTransform);

            Ui.Image("Rim", dim.transform, Shapes.Rounded, new Color(1f, 0.85f, 0.4f), new Vector2(844f, 784f));
            var panel = Ui.Image("Panel", dim.transform, Shapes.Rounded, Palette.Panel, new Vector2(820f, 760f));

            var header = Ui.Image("Header", panel.transform, Shapes.Rounded, new Color(0.1f, 0.3f, 0.75f), new Vector2(520f, 120f));
            header.rectTransform.anchoredPosition = new Vector2(0f, 330f);
            Ui.Text("Level", header.transform, "Level " + levelNumber, 64, Color.white, new Vector2(520f, 120f));

            var text = Ui.Text("Message", panel.transform, message, 76, messageColor, new Vector2(760f, 140f));
            text.rectTransform.anchoredPosition = new Vector2(0f, 120f);

            var main = Ui.Button("Main", panel.transform, mainLabel, new Vector2(560f, 150f), Palette.ButtonGreen, 60, onMain);
            ((RectTransform)main.transform).anchoredPosition = new Vector2(0f, -100f);
            var menu = Ui.Button("ToMenu", panel.transform, "Levels", new Vector2(360f, 110f), Palette.ButtonGray, 46, onMenu);
            ((RectTransform)menu.transform).anchoredPosition = new Vector2(0f, -270f);
            return dim.gameObject;
        }
    }
}
