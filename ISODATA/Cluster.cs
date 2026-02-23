using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISODATA
{
    public class Cluster
    {
        public List<DataPoint> Points { get; set; } = new List<DataPoint>();
        public double[] Centroid { get; set; }
        public double[] StdDev { get; set; }
        public int Id { get; set; }

        public int Size => Points.Count;

        public Cluster(int id, double[] centroid)
        {
            Id = id;
            Centroid = centroid;
        }

        public void ClearPoints()
        {
            Points.Clear();
        }

        public void AddPoint(DataPoint point)
        {
            Points.Add(point);
            point.ClusterId = Id;
        }

        public override string ToString() => $"Cluster {Id}: Centroid [{string.Join(", ", Centroid)}], Points: {Size}";
    }
}
