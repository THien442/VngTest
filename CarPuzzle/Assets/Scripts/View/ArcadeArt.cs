using System.Collections.Generic;
using CarMatch.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.View
{
    // Atlas coordinates use the top left of the approved artwork.
    internal static class ArcadeArt
    {
        private static readonly Dictionary<(string, RectInt), Sprite> sprites = new();

        public static Sprite Slice(string atlas, int x, int y, int width, int height)
        {
            var key = (atlas, new RectInt(x, y, width, height));
            if (sprites.TryGetValue(key, out var sprite) && sprite != null) return sprite;
            var tex = Resources.Load<Texture2D>("Art/" + atlas);
            var rect = new Rect(x, tex.height - y - height, width, height);
            sprite = Sprite.Create(tex, rect, Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect);
            sprites[key] = sprite;
            return sprite;
        }

        public static Sprite Car(CarColor color)
        {
            var (x, y) = color switch
            {
                CarColor.Blue => (42, 678),
                CarColor.Orange => (156, 678),
                CarColor.Yellow => (499, 678),
                CarColor.Red => (614, 678),
                CarColor.Green => (42, 792),
                _ => (156, 792)
            };
            return Slice("Arcade", x, y, 104, 102);
        }


        public static void HomeRow(Transform row, int number, bool unlocked)
        {
            var rim = Ui.Image("Rim", row, Shapes.Gloss, new Color(1, .81f, .43f), new Vector2(984, 222));
            rim.pixelsPerUnitMultiplier = .27f;
            var shadow = rim.gameObject.AddComponent<Shadow>();
            shadow.effectDistance = new Vector2(0, -9);
            shadow.effectColor = new Color(.2f, .05f, .32f, .48f);
            Ui.Image("Trim", row, Shapes.Rounded, new Color(1, .97f, .84f), new Vector2(976, 212)).pixelsPerUnitMultiplier = .29f;
            Ui.Image("Inset", row, Shapes.Rounded, new Color(.58f, .43f, .76f), new Vector2(951, 188)).pixelsPerUnitMultiplier = .36f;
            var label = Ui.Text("LevelLabel", row, "Level " + number, 128,
                                new Color(1, .98f, .86f), new Vector2(582, 177));
            label.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
            label.rectTransform.anchoredPosition = new Vector2(-148, 1);
            var icon = unlocked ? Slice("Home", 731, 708, 270, 158) : Slice("Home", 732, 1434, 270, 148);
            var state = Ui.Image(unlocked ? "Play" : "Lock", row, icon, Color.white, new Vector2(270, unlocked ? 158 : 148));
            state.rectTransform.anchoredPosition = new Vector2(318, 0);
            state.gameObject.AddComponent<RoundedPiece>().radius = .32f;
        }
    }
}
