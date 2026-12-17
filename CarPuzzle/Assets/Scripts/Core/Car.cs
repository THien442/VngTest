namespace CarMatch.Core
{
    public sealed class Car
    {
        public readonly int id;
        public readonly CarColor color;

        public Car(int id, CarColor color)
        {
            this.id = id;
            this.color = color;
        }

        public override string ToString() => $"Car#{id}({color})";
    }
}
