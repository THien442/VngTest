using CarMatch.Core;
using UnityEngine;

namespace CarMatch.View
{
    public static class Palette
    {
        public static readonly Color Background = new Color(0.67f, 0.55f, 0.82f);
        public static readonly Color Asphalt = new Color(0.21f, 0.20f, 0.34f);
        public static readonly Color Curb = new Color(0.88f, 0.79f, 1f);
        public static readonly Color TrayFrame = new Color(0.19f, 0.17f, 0.35f);
        public static readonly Color TraySlot = new Color(0.38f, 0.36f, 0.56f);
        public static readonly Color TrayWarning = new Color(0.95f, 0.22f, 0.22f);
        public static readonly Color Box = new Color(0.90f, 0.47f, 0.22f);
        public static readonly Color Tunnel = new Color(0.55f, 0.36f, 0.85f);
        public static readonly Color Panel = new Color(0.36f, 0.24f, 0.68f);
        public static readonly Color ButtonGreen = new Color(0.34f, 0.88f, 0.14f);
        public static readonly Color ButtonBlue = new Color(0.10f, 0.62f, 1f);
        public static readonly Color ButtonGray = new Color(0.40f, 0.40f, 0.50f);
        public static readonly Color Dim = new Color(0f, 0f, 0f, 0.6f);

        public static Color Of(CarColor color) => color switch
        {
            CarColor.Red => new Color(0.93f, 0.23f, 0.25f),
            CarColor.Green => new Color(0.30f, 0.78f, 0.27f),
            CarColor.Blue => new Color(0.18f, 0.55f, 0.96f),
            CarColor.Yellow => new Color(1.00f, 0.83f, 0.15f),
            CarColor.Orange => new Color(1.00f, 0.55f, 0.12f),
            _ => new Color(0.67f, 0.35f, 0.92f),
        };
    }
}
