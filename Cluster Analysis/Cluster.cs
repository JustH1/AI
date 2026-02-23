using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cluster_Analysis
{
    public class Cluster
    {
        private readonly int _n;
        public double[] Centroid { get; set; }

        private List<double[]> Points;

        public Cluster(double[] centroid, int n) 
        {
            Centroid = centroid;
            Points = new List<double[]>();
            _n = n;
        }

        public void ClearPoints()
        {
            Points = new List<double[]>();
        }

        public void AddPoint(double[] point) 
        {
            Points.Add(point);
        }

        public double[] CalculateAndUpdateCentroid()
        {
            if (Points.Count == 0)
            {
                throw new Exception("");
            }

            double[] currentCentroid = new double[_n];

            double countPoints = Points.Count;

            //можно всё привести к одному _n по причине того что размерность центроиды
            //очевидно такая же как и у точек.
            for (int i = 0; i < _n; i++)
            {
                double coordinatesSum = 0;
                foreach (double[] point in Points)
                {
                    coordinatesSum += point[i]; 
                }
                
                currentCentroid[i] = (1 / countPoints) * coordinatesSum;
            }

            Centroid = currentCentroid;

            return currentCentroid;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"Centroid: ({string.Join(", ", Centroid.Select(x => x.ToString("F2")))})");

            if (Points.Count > 0)
            {
                sb.Append(" | Points: ");
                foreach (var point in Points)
                {
                    sb.Append($"({string.Join(", ", point.Select(x => x.ToString("F2")))}) ");
                }
            }
            else
            {
                sb.Append(" | No points");
            }

            return sb.ToString();
        }
    }
}
