using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.View
{
    public static class Ui
    {
        public enum Face { FredokaBold, FredokaSemiBold, NunitoExtraBold }
        private static readonly TMP_FontAsset[] fonts = new TMP_FontAsset[3];

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static RectTransform Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static Image Image(string name, Transform parent, Sprite sprite, Color color, Vector2 size)
        {
            var rt = Rect(name, parent);
            rt.sizeDelta = size;
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            if (sprite != null && sprite.border != Vector4.zero) img.type = UnityEngine.UI.Image.Type.Sliced;
            return img;
        }

        public static TextMeshProUGUI Text(string name, Transform parent, string value, int fontSize,
                                           Color color, Vector2 size, Face face = Face.FredokaBold)
        {
            var rt = Rect(name, parent);
            rt.sizeDelta = size;
            var text = rt.gameObject.AddComponent<TextMeshProUGUI>();
            int index = (int)face;
            if (!fonts[index]) fonts[index] = Resources.Load<TMP_FontAsset>("Fonts/" + face + " SDF");
            text.font = fonts[index];
            text.text = value;
            text.enableAutoSizing = true;
            text.fontSizeMin = fontSize * .6f;
            text.fontSizeMax = fontSize;
            text.fontSize = fontSize;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        public static Button Bind(Image img, Action onClick)
        {
            img.raycastTarget = true;
            var button = img.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => onClick());
            img.gameObject.AddComponent<ButtonPress>();
            return button;
        }

        public static Button Button(string name, Transform parent, string label, Vector2 size, Color color,
                                    int fontSize, Action onClick)
        {
            var img = Image(name, parent, Shapes.Gloss, color, size);
            img.pixelsPerUnitMultiplier = .55f;
            var shadow = img.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(.09f, .03f, .21f, .38f);
            shadow.effectDistance = new Vector2(0, -7);
            Image("Shine", img.transform, Shapes.Rounded, new Color(1, 1, 1, .19f),
                  new Vector2(size.x - 22, size.y * .29f)).rectTransform.anchoredPosition = Vector2.up * size.y * .245f;
            Text("Label", img.transform, label, fontSize, Color.white, size - new Vector2(22, 10));
            return Bind(img, onClick);
        }

        public static IEnumerator Reveal(CanvasGroup group, RectTransform pop = null)
        {
            float duration = pop ? .25f : .16f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                if (!group) yield break;
                float p = t / duration;
                group.alpha = Mathf.SmoothStep(0, 1, p * 1.5f);
                if (pop) pop.localScale = Vector3.one * (1f - .23f * (1f - p) * Mathf.Cos(p * 4f));
                yield return null;
            }
            if (group) group.alpha = 1;
            if (pop) pop.localScale = Vector3.one;
        }
    }
}
