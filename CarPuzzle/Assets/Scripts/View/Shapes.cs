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
