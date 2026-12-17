using CarMatch.Core;
using UnityEngine;

namespace CarMatch.View
{
    public static class Palette
    {
        public static readonly Color Background = new Color(0.64f, 0.58f, 0.80f);
        public static readonly Color Asphalt = new Color(0.30f, 0.31f, 0.43f);
        public static readonly Color Curb = new Color(0.93f, 0.74f, 0.66f);
        public static readonly Color TrayFrame = new Color(0.20f, 0.20f, 0.30f);
        public static readonly Color TraySlot = new Color(0.34f, 0.35f, 0.48f);
        public static readonly Color TrayWarning = new Color(0.95f, 0.22f, 0.22f);
        public static readonly Color Box = new Color(0.90f, 0.47f, 0.22f);
        public static readonly Color Tunnel = new Color(0.55f, 0.36f, 0.85f);
        public static readonly Color Panel = new Color(0.16f, 0.42f, 0.90f);
        public static readonly Color ButtonGreen = new Color(0.30f, 0.75f, 0.25f);
        public static readonly Color ButtonBlue = new Color(0.25f, 0.55f, 0.95f);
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
