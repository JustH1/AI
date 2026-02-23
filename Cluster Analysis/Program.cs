using System;
using System.Collections.Generic;

namespace Cluster_Analysis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<double[]> data = GenerateData();

            //KMeans method = new KMeans(k: 3, n: 2, minDistance: 0.001);
            MaxMinDistance method = new MaxMinDistance(3, 2);

            List<Cluster> clusters = method.Classify(data);

            Console.WriteLine("Результаты кластеризации:");
            Console.WriteLine("=========================");

            for (int i = 0; i < clusters.Count; i++)
            {
                Console.WriteLine($"Кластер {i + 1}:");
                Console.WriteLine(clusters[i]);
                Console.WriteLine();
            }
        }

        static List<double[]> GenerateData()
        {
            List<double[]> data = new List<double[]>();

            data.AddRange(GeneratePoints(center: new double[] { 1.0, 1.0 }, range: 0.5, count: 50));
            data.AddRange(GeneratePoints(center: new double[] { 5.0, 5.0 }, range: 0.7, count: 50));
            data.AddRange(GeneratePoints(center: new double[] { 8.0, 1.0 }, range: 0.6, count: 50));

            return data;
        }

        static List<double[]> GeneratePoints(double[] center, double range, int count)
        {
            List<double[]> points = new List<double[]>();
            Random random = new Random();

            for (int i = 0; i < count; i++)
            {
                double[] point = new double[center.Length];

                for (int j = 0; j < center.Length; j++)
                {
                    double min = center[j] - range;
                    double max = center[j] + range;
                    point[j] = random.NextDouble() * (max - min) + min;
                }

                points.Add(point);
            }

            return points;
        }
    }
}