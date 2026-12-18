using System;
using UnityEngine;

namespace CarMatch.View
{
    public static class ResultPanel
    {
        public static GameObject ShowWin(RectTransform parent, int levelNumber, bool hasNext, Action onNext, Action onMenu) =>
            Build(parent, levelNumber, hasNext ? "Level Complete!" : "All Levels Done!", new Color(1f, .91f, .36f),
                  hasNext ? "Next Level" : "Play Again", onNext, onMenu);

        public static GameObject ShowLose(RectTransform parent, int levelNumber, Action onRetry, Action onMenu) =>
            Build(parent, levelNumber, "Out of Space!", new Color(1f, .62f, .55f), "Try Again", onRetry, onMenu);

        private static GameObject Build(RectTransform parent, int levelNumber, string message, Color messageColor,
                                        string mainLabel, Action onMain, Action onMenu)
        {
            var dim = Ui.Image("ResultPanel", parent, null, Palette.Dim, Vector2.zero);
            dim.raycastTarget = true;
            Ui.Stretch(dim.rectTransform);
            var fit = Ui.Rect("Fit", dim.transform);
            var card = Ui.Rect("Card", fit);
            Ui.Image("Rim", card, Shapes.Gloss, new Color(1f, .85f, .45f), new Vector2(870, 774)).pixelsPerUnitMultiplier = .32f;
            var panel = Ui.Image("Panel", card, Shapes.Gloss, Palette.Panel, new Vector2(848, 750));
            panel.pixelsPerUnitMultiplier = .38f;
            var header = Ui.Image("Header", panel.transform, Shapes.Gloss, Palette.TraySlot, new Vector2(440, 122));
            header.rectTransform.anchoredPosition = Vector2.up * 337;
            Ui.Text("Level", header.transform, "Level " + levelNumber, 66, Color.white, new Vector2(402, 110));
            var text = Ui.Text("Message", panel.transform, message, 91, messageColor, new Vector2(784, 160), Ui.Face.NunitoExtraBold);
            text.rectTransform.anchoredPosition = Vector2.up * 149;
            var main = Ui.Button("Main", panel.transform, mainLabel, new Vector2(616, 170), Palette.ButtonGreen, 74, onMain);
            main.image.rectTransform.anchoredPosition = Vector2.down * 56;
            var menu = Ui.Button("ToMenu", panel.transform, "Home", new Vector2(428, 164), Palette.ButtonBlue, 65, onMenu);
            menu.image.rectTransform.anchoredPosition = Vector2.down * 249;
            dim.StartCoroutine(Ui.Reveal(dim.gameObject.AddComponent<CanvasGroup>(), card));
            return dim.gameObject;
        }
    }
}
