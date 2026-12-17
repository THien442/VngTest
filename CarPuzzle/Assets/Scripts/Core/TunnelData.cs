namespace CarMatch.Core
{
    [System.Serializable]
    public class TunnelData
    {
        public int row;
        public int col;
        public string colors;

        public TunnelData() { }

        public TunnelData(int row, int col, string colors)
        {
            this.row = row;
            this.col = col;
            this.colors = colors;
        }
    }
}
