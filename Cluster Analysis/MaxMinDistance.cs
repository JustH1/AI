namespace Cluster_Analysis
{
    public class MaxMinDistance
    {
        private readonly int _k;
        private readonly int _n;
        public MaxMinDistance(int k, int n)
        {
            _k = k;
            _n = n;
        }

        public List<Cluster> Classify(List<double[]> data)
        {
            if (data == null || data.Count == 0)
                throw new ArgumentException("Data cannot be null or empty");

            if (_k > data.Count)
                throw new ArgumentException("K cannot be greater than data count");

            List<Cluster> clusters = new List<Cluster>(_k);
            HashSet<int> usedIndexes = new HashSet<int>(_k);

            int firstCenterIndex = new Random().Next(0, data.Count);
            clusters.Add(new Cluster(data[firstCenterIndex], _n));
            usedIndexes.Add(firstCenterIndex);

            for (int centerCount = 1; centerCount < _k; centerCount++)
            {
                double maxMinDistance = -1;
                int bestCandidateIndex = -1;

                for (int i = 0; i < data.Count; i++)
                {
                    if (usedIndexes.Contains(i)) continue;

                    double minDistance = double.MaxValue;

                    foreach (var cluster in clusters)
                    {
                        double distance = EuclidDistance(data[i], cluster.Centroid);
                        if (distance < minDistance)
                            minDistance = distance;
                    }

                    if (minDistance > maxMinDistance)
                    {
                        maxMinDistance = minDistance;
                        bestCandidateIndex = i;
                    }
                }

                if (bestCandidateIndex != -1)
                {
                    clusters.Add(new Cluster(data[bestCandidateIndex], _n));
                    usedIndexes.Add(bestCandidateIndex);
                }
            }

            foreach (double[] point in data)
            {
                double minDistance = double.MaxValue;
                Cluster nearestCluster = null;

                foreach (var cluster in clusters)
                {
                    double distance = EuclidDistance(point, cluster.Centroid);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestCluster = cluster;
                    }
                }

                nearestCluster?.AddPoint(point);
            }

            return clusters;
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
    }
}