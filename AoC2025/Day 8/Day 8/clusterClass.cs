namespace Day8
{
    public class Cluster()
    {
        public List<Box> boxes { get; private set; } = new List<Box>();

        public void Merge(Cluster cluster)
        {
            foreach (Box box in cluster.boxes) this.Add(box);
        }
        public void Add(Box box)
        {
            this.boxes.Add(box);
            box.Cluster = this;
        }
    }
}