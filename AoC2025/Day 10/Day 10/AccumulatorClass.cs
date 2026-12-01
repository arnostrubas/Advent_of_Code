namespace Day_10
{
    public class AccumulatorClass
    {
        public int total { get; private set; } = 0;
        public void Add(int value)
        {
            this.total += value;
        }
        public void Subtract(int value)
        {
            this.total -= value;
        }
    }
}
