namespace CarMatch.Core
{
    public enum CarColor { Red, Green, Blue, Yellow, Orange, Purple }

    public static class CarColors
    {
        public static bool TryParse(char ch, out CarColor color)
        {
            switch (ch)
            {
                case 'R': color = CarColor.Red; return true;
                case 'G': color = CarColor.Green; return true;
                case 'B': color = CarColor.Blue; return true;
                case 'Y': color = CarColor.Yellow; return true;
                case 'O': color = CarColor.Orange; return true;
                case 'P': color = CarColor.Purple; return true;
                default: color = default; return false;
            }
        }

        public static char ToChar(CarColor color) => "RGBYOP"[(int)color];
    }
}
