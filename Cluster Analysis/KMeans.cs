using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cluster_Analysis
{
    public class KMeans
    {
        private readonly int _k; // число кластеров
        private readonly int _n; // размерность
        private readonly double _minDistance;

        public KMeans(int k, int n, double minDistance) // если дистанция изменения центроиды < minDistance заканчиваем
        {
            _k = k; 
            _n = n;
            _minDistance = minDistance;
        }

        public List<Cluster> Classify(List<double[]> data)
        {
            if (data.Count < _k)
            {
                throw new ArgumentException("Количество точек не может быть меньше количества кластеров.");
            }

            if (data.Count == _k)
            {
                return CreateClusters(data);
            }

            List<double[]> firstCentroids = GetFirstClusters(data);

            List<Cluster> clusters = CreateClusters(firstCentroids);

            while (true)
            {
                DistributePoints(ref clusters, data);

                double maxShift = 0;

                foreach (Cluster cluster in clusters)
                {
                    double[] currentCentroid = cluster.Centroid;
                    double[] newCentroid = cluster.CalculateAndUpdateCentroid();

                    double shift = EuclidDistance(currentCentroid, newCentroid);
                    maxShift = Math.Max(maxShift, shift);
                }

                if (maxShift <= _minDistance)
                {
                    break;
                }
            }

            return clusters;
        }

        private void DistributePoints(ref List<Cluster> clusters, List<double[]> data)
        {
            clusters.ForEach(cluster => cluster.ClearPoints());

            foreach (double[] point in data)
            {
                Cluster nearestCluster = clusters[0];
                double minDistance = EuclidDistance(nearestCluster.Centroid, point);

                for (int i = 1; i < clusters.Count; i++)
                {
                    double currentDistance = EuclidDistance(clusters[i].Centroid, point);
                    if (currentDistance < minDistance)
                    {
                        minDistance = currentDistance;
                        nearestCluster = clusters[i];
                    }
                }

                nearestCluster.AddPoint(point);
            }
        }

        private double EuclidDistance(double[] firstPoint, double[] secondPoint)
        {
            if (firstPoint.Length != secondPoint.Length)
            {
                throw new ArgumentException("Размерности точек разные.");
            }

            double squareSum = 0;

            for (int i = 0; i < firstPoint.Length; i++)
            {
                squareSum += Math.Pow(firstPoint[i] - secondPoint[i], 2);
            }

            return Math.Sqrt(squareSum);
        }

        private List<Cluster> CreateClusters(List<double[]> data)
        {
            List<Cluster> clusters = new List<Cluster>(_k);
            foreach (double[] centroids in data)
            {
                clusters.Add(new Cluster(centroids, _n));
            }
            return clusters;
        }

        private List<double[]> GetFirstClusters(List<double[]> data)
        {
            Random random = new Random();

            List<double[]> currentCentroid = new List<double[]>(_k);
            HashSet<int> usedIndexes = new HashSet<int>();


            while (currentCentroid.Count < _k)
            {
                int value = random.Next(data.Count);

                if (usedIndexes.Add(value)) // Add возвращает true если элемента не было
                {
                    currentCentroid.Add(data[value]);
                }
            }

            return currentCentroid;
        }
    }
}
