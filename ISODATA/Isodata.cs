using System;
using System.Collections.Generic;
using System.Linq;

namespace ISODATA
{
    public class Isodata
    {
        private readonly IsodataParameters _parameters;
        private readonly Random _random;

        // Поля для статистики
        private int _deletedClustersCount = 0;
        private int _mergeOperationsCount = 0;
        private int _splitOperationsCount = 0;
        private int _totalIterations = 0;
        private bool _converged = false;

        // Свойства для доступа к статистике
        public int DeletedClustersCount => _deletedClustersCount;
        public int MergeOperationsCount => _mergeOperationsCount;
        public int SplitOperationsCount => _splitOperationsCount;
        public int TotalIterations => _totalIterations;
        public bool Converged => _converged;

        public Isodata(IsodataParameters parameters = null)
        {
            _parameters = parameters ?? new IsodataParameters();
            _random = new Random();
        }

        public List<Cluster> Cluster(List<DataPoint> data)
        {
            ValidateParameters();

            ResetStatistics();

            var centroids = InitializeCentroids(data, _parameters.DesiredClusters);
            var clusters = CreateClustersFromCentroids(centroids);

            if (_parameters.DebugOutput)
                Console.WriteLine($"Начальные центроиды: {centroids.Count}");

            int iteration = 0;
            bool hasConverged = false;

            // ОБЯЗАТЕЛЬНО: вычисляем стандартные отклонения на первой итерации
            CalculateStdDevs(clusters);

            while (iteration < _parameters.MaxIterations && !hasConverged)
            {
                if (_parameters.DebugOutput)
                    Console.WriteLine($"\n=== Итерация {iteration + 1} ===");

                var oldCentroids = clusters.Select(c => c.Centroid.ToArray()).ToList();

                AssignPointsToClusters(data, clusters);

                clusters = clusters.Where(c => c.Size > 0).ToList();

                if (iteration > 0)
                {
                    int before = clusters.Count;
                    clusters = RemoveSmallClusters(clusters, _parameters.MinClusterSize);
                    _deletedClustersCount += before - clusters.Count;
                }

                RecalculateCentroids(clusters);
                CalculateStdDevs(clusters); // ВАЖНО: пересчитываем std dev после обновления центроидов

                // Проверяем сходимость не на каждой итерации, даём время на разделение
                if (iteration > 0 && iteration % 3 == 0) // Проверяем каждые 3 итерации
                {
                    hasConverged = CheckConvergence(oldCentroids,
                        clusters.Select(c => c.Centroid).ToList(),
                        _parameters.ConvergenceThreshold);

                    if (hasConverged && clusters.Count >= _parameters.DesiredClusters)
                    {
                        if (_parameters.DebugOutput)
                            Console.WriteLine("Алгоритм сошелся!");
                        break;
                    }
                }

                // ВАЖНОЕ ИЗМЕНЕНИЕ: условия объединения/разделения
                bool shouldMerge = ShouldMerge(iteration, clusters.Count);
                bool shouldSplit = ShouldSplit(iteration, clusters.Count);

                if (_parameters.DebugOutput)
                {
                    Console.WriteLine($"shouldMerge: {shouldMerge}, shouldSplit: {shouldSplit}");
                    Console.WriteLine($"Текущее число кластеров: {clusters.Count}");
                }

                // Сначала разделение (если нужно), потом объединение
                if (shouldSplit)
                {
                    var clustersToSplit = FindClustersToSplit(clusters,
                        _parameters.SplitStdDevThreshold,
                        _parameters.MinClusterSize,
                        _parameters.MaxSplitPairs);

                    if (clustersToSplit.Any())
                    {
                        int before = clusters.Count;
                        clusters = SplitClusters(clusters, clustersToSplit, data);
                        _splitOperationsCount += (clusters.Count - before);

                        // После разделения перераспределяем точки и пересчитываем
                        AssignPointsToClusters(data, clusters);
                        RecalculateCentroids(clusters);
                        CalculateStdDevs(clusters);

                        if (_parameters.DebugOutput)
                        {
                            Console.WriteLine($"Выполнено разделение {clustersToSplit.Count} кластеров");
                            Console.WriteLine($"Теперь кластеров: {clusters.Count}");
                        }
                    }
                    else if (_parameters.DebugOutput)
                    {
                        Console.WriteLine("Нет кластеров для разделения");
                    }
                }

                if (shouldMerge && clusters.Count > 1)
                {
                    int before = clusters.Count;
                    clusters = MergeClusters(clusters, _parameters.MergeDistanceThreshold);
                    _mergeOperationsCount += (before - clusters.Count);

                    // После объединения перераспределяем точки и пересчитываем
                    AssignPointsToClusters(data, clusters);
                    RecalculateCentroids(clusters);
                    CalculateStdDevs(clusters);

                    if (_parameters.DebugOutput && before != clusters.Count)
                    {
                        Console.WriteLine($"Выполнено объединение, кластеров стало: {clusters.Count}");
                    }
                }

                // Ограничение по максимальному количеству кластеров
                if (clusters.Count > _parameters.MaxClusters)
                {
                    // Оставляем самые большие кластеры
                    clusters = clusters.OrderByDescending(c => c.Size)
                                      .Take(_parameters.MaxClusters)
                                      .ToList();

                    // Переиндексируем
                    for (int i = 0; i < clusters.Count; i++)
                    {
                        clusters[i].Id = i;
                    }

                    // Перераспределяем точки
                    AssignPointsToClusters(data, clusters);
                    RecalculateCentroids(clusters);
                }

                iteration++;
            }

            _totalIterations = iteration;
            _converged = hasConverged;

            // Финальное удаление маленьких кластеров
            int finalBefore = clusters.Count;
            clusters = RemoveSmallClusters(clusters, _parameters.MinClusterSize);
            _deletedClustersCount += finalBefore - clusters.Count;

            if (_parameters.DebugOutput)
            {
                Console.WriteLine($"\n=== Результат ===");
                Console.WriteLine($"Итераций выполнено: {iteration}");
                Console.WriteLine($"Кластеров найдено: {clusters.Count}");
                Console.WriteLine($"Разделений: {_splitOperationsCount}, Объединений: {_mergeOperationsCount}");
                foreach (var cluster in clusters)
                {
                    Console.WriteLine(cluster);
                }
            }

            return clusters;
        }

        private void ResetStatistics()
        {
            _deletedClustersCount = 0;
            _mergeOperationsCount = 0;
            _splitOperationsCount = 0;
            _totalIterations = 0;
            _converged = false;
        }

        private List<double[]> InitializeCentroids(List<DataPoint> data, int k)
        {
            var centroids = new List<double[]>();

            if (data.Count == 0 || k <= 0)
                return centroids;

            int firstIndex = _random.Next(data.Count);
            centroids.Add(data[firstIndex].Features.ToArray());

            for (int i = 1; i < k; i++)
            {
                var distances = data.Select(point =>
                {
                    double minDistance = double.MaxValue;
                    foreach (var centroid in centroids)
                    {
                        double dist = EuclideanDistance(point.Features, centroid);
                        if (dist < minDistance)
                            minDistance = dist;
                    }
                    return minDistance * minDistance;
                }).ToList();

                double sumDistances = distances.Sum();
                double randomValue = _random.NextDouble() * sumDistances;

                double cumulative = 0;
                for (int j = 0; j < data.Count; j++)
                {
                    cumulative += distances[j];
                    if (cumulative >= randomValue)
                    {
                        centroids.Add(data[j].Features.ToArray());
                        break;
                    }
                }
            }

            return centroids;
        }

        private List<Cluster> CreateClustersFromCentroids(List<double[]> centroids)
        {
            var clusters = new List<Cluster>();
            for (int i = 0; i < centroids.Count; i++)
            {
                clusters.Add(new Cluster(i, centroids[i].ToArray()));
            }
            return clusters;
        }

        private void AssignPointsToClusters(List<DataPoint> data, List<Cluster> clusters)
        {
            foreach (var cluster in clusters)
            {
                cluster.ClearPoints();
            }

            foreach (var point in data)
            {
                int nearestClusterIndex = -1;
                double minDistance = double.MaxValue;

                for (int i = 0; i < clusters.Count; i++)
                {
                    double distance = EuclideanDistance(point.Features, clusters[i].Centroid);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestClusterIndex = i;
                    }
                }

                if (nearestClusterIndex >= 0)
                {
                    clusters[nearestClusterIndex].AddPoint(point);
                    point.ClusterId = clusters[nearestClusterIndex].Id;
                }
            }
        }

        private List<Cluster> RemoveSmallClusters(List<Cluster> clusters, int minSize)
        {
            var validClusters = clusters.Where(c => c.Size >= minSize).ToList();

            if (_parameters.DebugOutput && validClusters.Count != clusters.Count)
            {
                Console.WriteLine($"Удалено {clusters.Count - validClusters.Count} маленьких кластеров");
            }

            for (int i = 0; i < validClusters.Count; i++)
            {
                validClusters[i].Id = i;
                foreach (var point in validClusters[i].Points)
                {
                    point.ClusterId = i;
                }
            }

            return validClusters;
        }

        private void RecalculateCentroids(List<Cluster> clusters)
        {
            foreach (var cluster in clusters)
            {
                if (cluster.Size == 0)
                    continue;

                int dimensions = cluster.Points[0].Features.Length;
                double[] newCentroid = new double[dimensions];

                foreach (var point in cluster.Points)
                {
                    for (int d = 0; d < dimensions; d++)
                    {
                        newCentroid[d] += point.Features[d];
                    }
                }

                for (int d = 0; d < dimensions; d++)
                {
                    newCentroid[d] /= cluster.Size;
                }

                cluster.Centroid = newCentroid;
            }
        }

        private bool CheckConvergence(List<double[]> oldCentroids, List<double[]> newCentroids, double threshold)
        {
            if (oldCentroids.Count != newCentroids.Count)
                return false;

            double maxChange = 0;
            for (int i = 0; i < oldCentroids.Count; i++)
            {
                double change = EuclideanDistance(oldCentroids[i], newCentroids[i]);
                if (change > maxChange)
                    maxChange = change;
            }

            if (_parameters.DebugOutput)
                Console.WriteLine($"Максимальное изменение центроидов: {maxChange:F6}");

            return maxChange < threshold;
        }

        private bool ShouldMerge(int iteration, int currentClusterCount)
        {
            // Объединяем если:
            // 1. Кластеров больше максимума
            // 2. ИЛИ на четных итерациях, но только если больше 2 кластеров
            return currentClusterCount > _parameters.MaxClusters ||
                   (iteration % 2 == 0 && currentClusterCount > 2);
        }

        private List<Cluster> MergeClusters(List<Cluster> clusters, double mergeThreshold)
        {
            if (clusters.Count < 2)
                return clusters;

            var mergedClusters = new List<Cluster>();
            var mergedIndices = new HashSet<int>();

            for (int i = 0; i < clusters.Count; i++)
            {
                if (mergedIndices.Contains(i))
                    continue;

                int closestIndex = -1;
                double closestDistance = double.MaxValue;

                for (int j = i + 1; j < clusters.Count; j++)
                {
                    if (mergedIndices.Contains(j))
                        continue;

                    double distance = EuclideanDistance(clusters[i].Centroid, clusters[j].Centroid);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestIndex = j;
                    }
                }

                if (closestIndex >= 0 && closestDistance < mergeThreshold)
                {
                    var mergedCluster = MergeTwoClusters(clusters[i], clusters[closestIndex], mergedClusters.Count);
                    mergedClusters.Add(mergedCluster);
                    mergedIndices.Add(i);
                    mergedIndices.Add(closestIndex);

                    if (_parameters.DebugOutput)
                        Console.WriteLine($"Объединены кластеры {i} и {closestIndex}, расстояние: {closestDistance:F4}");
                }
                else
                {
                    clusters[i].Id = mergedClusters.Count;
                    mergedClusters.Add(clusters[i]);
                    mergedIndices.Add(i);
                }
            }

            return mergedClusters;
        }

        private Cluster MergeTwoClusters(Cluster cluster1, Cluster cluster2, int newId)
        {
            var allPoints = new List<DataPoint>();
            allPoints.AddRange(cluster1.Points);
            allPoints.AddRange(cluster2.Points);

            int dimensions = cluster1.Centroid.Length;
            double[] newCentroid = new double[dimensions];

            foreach (var point in allPoints)
            {
                for (int d = 0; d < dimensions; d++)
                {
                    newCentroid[d] += point.Features[d];
                }
            }

            for (int d = 0; d < dimensions; d++)
            {
                newCentroid[d] /= allPoints.Count;
            }

            var mergedCluster = new Cluster(newId, newCentroid);
            foreach (var point in allPoints)
            {
                mergedCluster.AddPoint(point);
            }

            return mergedCluster;
        }

        private bool ShouldSplit(int iteration, int currentClusterCount)
        {
            // Разделяем если:
            // 1. Кластеров меньше минимума
            // 2. ИЛИ на нечетных итерациях
            // 3. ИЛИ кластеров меньше желаемого числа
            return currentClusterCount < _parameters.MinClusters ||
                   iteration % 2 == 1 ||
                   currentClusterCount < _parameters.DesiredClusters;
        }

        private void CalculateStdDevs(List<Cluster> clusters)
        {
            foreach (var cluster in clusters)
            {
                if (cluster.Size < 2)
                {
                    cluster.StdDev = new double[cluster.Centroid.Length];
                    continue;
                }

                int dimensions = cluster.Centroid.Length;
                double[] stdDev = new double[dimensions];

                for (int d = 0; d < dimensions; d++)
                {
                    double mean = cluster.Centroid[d];
                    double sumSquares = 0;

                    foreach (var point in cluster.Points)
                    {
                        double diff = point.Features[d] - mean;
                        sumSquares += diff * diff;
                    }

                    stdDev[d] = Math.Sqrt(sumSquares / cluster.Size);
                }

                cluster.StdDev = stdDev;
            }
        }

        private List<int> FindClustersToSplit(List<Cluster> clusters, double splitThreshold, int minClusterSize, int maxSplitPairs)
        {
            var candidates = new List<(int Index, double MaxStdDev)>();

            for (int i = 0; i < clusters.Count; i++)
            {
                if (clusters[i].Size < 2 * minClusterSize)
                    continue;

                if (clusters[i].StdDev == null)
                    continue;

                double maxStdDev = clusters[i].StdDev.Max();

                if (maxStdDev > splitThreshold)
                {
                    candidates.Add((i, maxStdDev));
                }
            }

            candidates.Sort((a, b) => b.MaxStdDev.CompareTo(a.MaxStdDev));

            return candidates.Take(maxSplitPairs).Select(c => c.Index).ToList();
        }

        private List<Cluster> SplitClusters(List<Cluster> clusters, List<int> indicesToSplit, List<DataPoint> allData)
        {
            var newClusters = new List<Cluster>();
            int nextId = 0;

            for (int i = 0; i < clusters.Count; i++)
            {
                if (indicesToSplit.Contains(i))
                {
                    var splitClusters = SplitSingleCluster(clusters[i], nextId);
                    newClusters.AddRange(splitClusters);
                    nextId += splitClusters.Count;

                    if (_parameters.DebugOutput)
                        Console.WriteLine($"Разделен кластер {i}, max std dev: {clusters[i].StdDev.Max():F4}");
                }
                else
                {
                    clusters[i].Id = nextId++;
                    newClusters.Add(clusters[i]);
                }
            }

            // Перераспределяем ВСЕ точки, а не только из разделенных кластеров
            ReassignAllPoints(newClusters, allData);

            return newClusters;
        }

        private List<Cluster> SplitSingleCluster(Cluster cluster, int startId)
        {
            int dimensions = cluster.Centroid.Length;

            int splitAxis = 0;
            double maxStdDev = 0;
            for (int d = 0; d < dimensions; d++)
            {
                if (cluster.StdDev[d] > maxStdDev)
                {
                    maxStdDev = cluster.StdDev[d];
                    splitAxis = d;
                }
            }

            double[] centroid1 = cluster.Centroid.ToArray();
            double[] centroid2 = cluster.Centroid.ToArray();

            double shift = cluster.StdDev[splitAxis] * 0.5;
            centroid1[splitAxis] += shift;
            centroid2[splitAxis] -= shift;

            var cluster1 = new Cluster(startId, centroid1);
            var cluster2 = new Cluster(startId + 1, centroid2);

            return new List<Cluster> { cluster1, cluster2 };
        }

        private void ReassignAllPoints(List<Cluster> clusters, List<DataPoint> allData)
        {
            foreach (var cluster in clusters)
            {
                cluster.ClearPoints();
            }

            foreach (var point in allData)
            {
                int nearestId = -1;
                double minDistance = double.MaxValue;

                for (int i = 0; i < clusters.Count; i++)
                {
                    double distance = EuclideanDistance(point.Features, clusters[i].Centroid);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestId = i;
                    }
                }

                if (nearestId >= 0)
                {
                    clusters[nearestId].AddPoint(point);
                    point.ClusterId = nearestId;
                }
            }
        }

        private void ReassignPointsForSplitClusters(List<Cluster> clusters, List<DataPoint> allData, List<int> originalIndicesToSplit)
        {
            foreach (var point in allData)
            {
                if (originalIndicesToSplit.Contains(point.ClusterId))
                {
                    int nearestId = -1;
                    double minDistance = double.MaxValue;

                    for (int i = 0; i < clusters.Count; i++)
                    {
                        double distance = EuclideanDistance(point.Features, clusters[i].Centroid);
                        if (distance < minDistance)
                        {
                            minDistance = distance;
                            nearestId = i;
                        }
                    }

                    if (nearestId >= 0)
                    {
                        point.ClusterId = nearestId;
                    }
                }
            }

            foreach (var cluster in clusters)
            {
                cluster.ClearPoints();
            }

            foreach (var point in allData)
            {
                if (point.ClusterId >= 0 && point.ClusterId < clusters.Count)
                {
                    clusters[point.ClusterId].AddPoint(point);
                }
            }
        }

        private double EuclideanDistance(double[] v1, double[] v2)
        {
            if (v1.Length != v2.Length)
                throw new ArgumentException("Векторы должны иметь одинаковую размерность");

            double sum = 0;
            for (int i = 0; i < v1.Length; i++)
            {
                double diff = v1[i] - v2[i];
                sum += diff * diff;
            }

            return Math.Sqrt(sum);
        }

        private void ValidateParameters()
        {
            if (_parameters.MinClusters <= 0)
                throw new ArgumentException("MinClusters должно быть больше 0");

            if (_parameters.MaxClusters < _parameters.MinClusters)
                throw new ArgumentException("MaxClusters должно быть больше или равно MinClusters");

            if (_parameters.DesiredClusters < _parameters.MinClusters ||
                _parameters.DesiredClusters > _parameters.MaxClusters)
                throw new ArgumentException("DesiredClusters должно быть между MinClusters и MaxClusters");

            if (_parameters.MinClusterSize <= 0)
                throw new ArgumentException("MinClusterSize должно быть больше 0");
        }
    }
}