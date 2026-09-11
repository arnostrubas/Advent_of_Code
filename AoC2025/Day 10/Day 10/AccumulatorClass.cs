namespace Day_10
{
    public class Accumulator
    {
        public int steps { get; private set; } = 0;
        public Accumulator() { }
        public void Add(int number)
        {
            this.steps += number;
        }
        public void Substract(int number)
        {
            this.steps -= number;
        }
    }
}
