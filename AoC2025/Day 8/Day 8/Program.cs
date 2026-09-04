using System.ComponentModel.Design;
using System.Net.NetworkInformation;

namespace Day8
{
    public class Program
    {
        public static List<Box> ParseInput()
        {
            List<Box> boxes = new List<Box>();
            using (var fileStream = File.OpenRead("..\\..\\..\\input.txt"))
            {
                using (var reader = new StreamReader(fileStream))
                {
                    string? line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] numbers = line.Split(',');
                        boxes.Add(new Box(numbers[0], numbers[1], numbers[2]));
                    }
                }
            }
            return boxes;
        }
        public static List<Tuple<double, Box, Box>> getSortedDistances(List<Box> boxes)
        {
            List<Tuple<double, Box, Box>> distances = new List<Tuple<double, Box, Box>>();
            for (int i = 0; i < boxes.Count; i++)
            {
                for (int j = i + 1; j < boxes.Count; j++)
                {
                    distances.Add(new Tuple<double, Box, Box>(boxes[i].Distance(boxes[j]), boxes[i], boxes[j]));
                }
            }
            distances.Sort((x, y) => x.Item1.CompareTo(y.Item1));
            return distances;
        }
        public static void tryConnect(Box box1, Box box2, List<Cluster> clusters)
        {
            if (box1.Cluster == null && box2.Cluster == null)
            {
                Cluster cluster = new Cluster();
                cluster.Add(box1);
                cluster.Add(box2);
                clusters.Add(cluster);
            }
            else if (box1.Cluster == null && box2.Cluster != null) box2.Cluster.Add(box1);
            else if (box1.Cluster != null && box2.Cluster == null) box1.Cluster.Add(box2);
            else if (box1.Cluster != null && box2.Cluster != null && box1.Cluster != box2.Cluster)
            {
                Cluster temp = box2.Cluster;
                box1.Cluster.Merge(box2.Cluster);
                clusters.Remove(temp);
            }
        }
        public static List<Cluster> cluster(List<Tuple<double, Box, Box>> distances)
        {
            List<Cluster> clusters = new List<Cluster>();
            for (int i = 0; i < 1000; i++)
            {
                (_, Box box1, Box box2) = distances[i];
                tryConnect(box1, box2, clusters);
            }
            return clusters;
        }
        public static int part_one(List<Cluster> clusters)
        {
            return clusters[0].boxes.Count * clusters[1].boxes.Count * clusters[2].boxes.Count;
        }
        public static Int128 part_two(List<Tuple<double, Box, Box>> distances, List<Cluster> clusters)
        {
            Int128 result = 0;
            int i = 1000;
            while (clusters.Count > 1)
            {
                (_, Box box1, Box box2) = distances[i];
                if (box1.Cluster == null || box2.Cluster == null || box1.Cluster != box2.Cluster)
                {
                    result = (Int128)box1.X * (Int128)box2.X;
                }
                tryConnect(box1, box2, clusters);
                i++;
            }
            return result;
        }
        public static void Main()
        {
            List<Box> boxes = ParseInput();

            List<Tuple<double, Box, Box>> distances = getSortedDistances(boxes);

            List<Cluster> clusters = cluster(distances);
            
            clusters.Sort((x, y) => y.boxes.Count.CompareTo(x.boxes.Count));

            Console.WriteLine(part_one(clusters));
            Console.WriteLine(part_two(distances, clusters));
        }
    }
}
