using UnityEngine;

namespace CarMatch.View
{
    public static class Shapes
    {
        private const int Size = 64;
        private const int Radius = 18;

        private static Sprite rounded, circle, triangle;

        public static Sprite Rounded => rounded != null ? rounded : rounded = MakeRounded();
        public static Sprite Circle => circle != null ? circle : circle = MakeCircle();
        public static Sprite Triangle => triangle != null ? triangle : triangle = MakeTriangle();

        private static Sprite checkers, gloss;
        public static Sprite Checkers => checkers != null ? checkers : checkers = MakeCheckers();
        public static Sprite Gloss => gloss != null ? gloss : gloss = MakeGloss();

        private static Sprite MakeCheckers()
        {
            const int w = 256, h = 512;
            var pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w, v = y / (float)h;
                    float edge = Mathf.Clamp01((u - .5f) * (u - .5f) * 2f + (v - .5f) * (v - .5f) * 3f);
                    var color = Color.Lerp(new Color(.81f, .72f, 1f), new Color(.61f, .49f, .84f), edge);
                    if ((Mathf.FloorToInt(u * 16 + v * 3) + Mathf.FloorToInt(v * 32)) % 2 == 0)
                        color = Color.Lerp(color, Color.white, .022f + .085f * edge);
                    pixels[y * w + x] = color;
                }
            var texture = new Texture2D(w, h, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, w, h), Vector2.one * .5f);
        }

        private static Sprite MakeGloss()
        {
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float dx = x + .5f - Mathf.Clamp(x + .5f, Radius, Size - Radius);
                    float dy = y + .5f - Mathf.Clamp(y + .5f, Radius, Size - Radius);
                    float inset = Radius - Mathf.Sqrt(dx * dx + dy * dy);
                    float tone = Mathf.Lerp(.76f, 1f, y / 55f);
                    if (inset < 2f) tone *= .66f;
                    else if (inset < 5f && dy > 0) tone = 1f;
                    else if (inset < 7f && dy < 0) tone *= .76f;
                    pixels[y * Size + x] = new Color(tone, tone, tone, Mathf.Clamp01(inset + .5f));
                }
            return Sprite.Create(Tex(pixels), new Rect(0, 0, Size, Size), Vector2.one * .5f, 100f, 0,
                                 SpriteMeshType.FullRect, Vector4.one * Radius);
        }

        private static Sprite MakeRounded()
        {
            var px = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float fx = x + 0.5f, fy = y + 0.5f;
                    float cx = Mathf.Clamp(fx, Radius, Size - Radius);
                    float cy = Mathf.Clamp(fy, Radius, Size - Radius);
                    float d = Vector2.Distance(new Vector2(fx, fy), new Vector2(cx, cy));
                    px[y * Size + x] = White(Radius - d + 0.5f);
                }
            var border = new Vector4(Radius, Radius, Radius, Radius);
            return Sprite.Create(Tex(px), new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f, 0,
                                 SpriteMeshType.FullRect, border);
        }

        private static Sprite MakeCircle()
        {
            var px = new Color32[Size * Size];
            float r = Size / 2f;
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    px[y * Size + x] = White(r - d + 0.5f);
                }
            return Sprite.Create(Tex(px), new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite MakeTriangle()
        {
            var px = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float half = (1f - (y + 0.5f) / Size) * Size / 2f;
                    float d = Mathf.Abs(x + 0.5f - Size / 2f);
                    px[y * Size + x] = White(half - d + 0.5f);
                }
            return Sprite.Create(Tex(px), new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Color32 White(float alpha) =>
            new Color32(255, 255, 255, (byte)(Mathf.Clamp01(alpha) * 255));

        private static Texture2D Tex(Color32[] px)
        {
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }
    }
}
