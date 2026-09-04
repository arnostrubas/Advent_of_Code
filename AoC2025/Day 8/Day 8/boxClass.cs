namespace Day8
{
    public class Box(string x, string y, string z)
    {
        public int X { get; private set; } = int.Parse(x);
        public int Y { get; private set; } = int.Parse(y);
        public int Z { get; private set; } = int.Parse(z);
        private Cluster? _cluster = null;
        public Cluster? Cluster
        {
            get => _cluster;
            set
            {
                _cluster = value;
            }
        }
        public double Distance(Box box) 
        {
            return Math.Sqrt(Math.Pow(this.X - box.X, 2) + Math.Pow(this.Y - box.Y, 2) + Math.Pow(this.Z - box.Z, 2));
        }
    }
}
