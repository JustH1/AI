using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using ISODATA;

class Program
{
    static void Main()
    {
        Console.WriteLine("Алгоритм ISODATA - Кластерный анализ");

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1 - Загрузить точки из файла");
            Console.WriteLine("2 - Сгенерировать данные и провести кластеризацию");
            Console.WriteLine("3 - Тесты ISODATA");
            Console.WriteLine("4 - Выход");
            Console.Write("Выберите опцию: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    LoadFromFile();
                    break;
                case "2":
                    GenerateAndCluster();
                    break;
                case "3":
                    RunTests();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }
    }

    static void LoadFromFile()
    {
        Console.Write("Введите путь к файлу: ");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл не найден.");
            return;
        }

        try
        {
            var points = LoadPointsFromFile(path);

            if (points.Count == 0)
            {
                Console.WriteLine("Файл не содержит точек.");
                return;
            }

            Console.WriteLine($"Загружено {points.Count} точек, размерность: {points[0].Features.Length}D");

            var parameters = GetParametersFromUser();
            var isodata = new Isodata(parameters);
            var clusters = isodata.Cluster(points);

            PrintClusteringResults(clusters, points, isodata);

            Console.Write("Сохранить результат? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                SaveClustersToFile(clusters, "result.txt", isodata);
                Console.WriteLine("Результат сохранен в result.txt");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static void GenerateAndCluster()
    {
        Console.WriteLine("\n=== ГЕНЕРАЦИЯ ДАННЫХ ===");

        Console.Write("Введите количество кластеров для генерации: ");
        if (!int.TryParse(Console.ReadLine(), out int clusterCount) || clusterCount < 1)
        {
            Console.WriteLine("Некорректное количество кластеров.");
            return;
        }

        Console.Write("Введите общее количество точек: ");
        if (!int.TryParse(Console.ReadLine(), out int totalPoints) || totalPoints < clusterCount)
        {
            Console.WriteLine("Некорректное количество точек.");
            return;
        }

        Console.Write("Введите размерность пространства (2 или больше): ");
        if (!int.TryParse(Console.ReadLine(), out int dimensions) || dimensions < 2)
        {
            Console.WriteLine("Некорректная размерность.");
            return;
        }

        var points = GenerateRandomClusters(clusterCount, totalPoints, dimensions);

        Console.WriteLine($"\nСгенерировано {points.Count} точек в {dimensions}D пространстве");
        Console.WriteLine($"Оригинальное число кластеров: {clusterCount}");

        var parameters = GetParametersFromUser();
        var isodata = new Isodata(parameters);
        var clusters = isodata.Cluster(points);

        PrintClusteringResults(clusters, points, isodata);
    }

    static List<DataPoint> GenerateRandomClusters(int clusterCount, int totalPoints, int dimensions)
    {
        var points = new List<DataPoint>();
        var rand = new Random();

        int basePoints = totalPoints / clusterCount;
        int remainder = totalPoints % clusterCount;

        var centers = new List<double[]>();

        for (int i = 0; i < clusterCount; i++)
        {
            var center = new double[dimensions];
            for (int d = 0; d < dimensions; d++)
            {
                center[d] = rand.NextDouble() * 20 - 10;
            }
            centers.Add(center);
        }

        for (int i = 0; i < clusterCount; i++)
        {
            int pointsInCluster = basePoints + (i < remainder ? 1 : 0);
            double range = 2.0 + rand.NextDouble() * 3.0;

            points.AddRange(GeneratePoints(centers[i], range, pointsInCluster)
                          .Select(p => new DataPoint(p)));
        }

        return points;
    }

    static List<DataPoint> LoadPointsFromFile(string path)
    {
        var points = new List<DataPoint>();

        foreach (string line in File.ReadLines(path))
        {
            string[] parts = line.Split(' ', '\t');
            var coords = parts.Where(p => !string.IsNullOrWhiteSpace(p))
                             .Select(double.Parse)
                             .ToArray();

            if (coords.Length > 0)
            {
                points.Add(new DataPoint(coords));
            }
        }

        return points;
    }

    static void RunTests()
    {
        Console.WriteLine("\n=== ТЕСТЫ ISODATA ===");
        Console.WriteLine("1 - Три четких кластера");
        Console.WriteLine("2 - Устойчивость к выбросам");
        Console.WriteLine("3 - Динамическое определение числа кластеров");
        Console.Write("Выберите тест: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Test1_ThreeClearClusters();
                break;
            case "2":
                Test2_Outliers();
                break;
            case "3":
                Test3_DynamicClusters();
                break;
            default:
                Console.WriteLine("Неверный выбор.");
                break;
        }
    }

    static void Test1_ThreeClearClusters()
    {
        Console.WriteLine("\n=== Тест 1: Три четких кластера ===");

        var points = new List<DataPoint>();

        points.AddRange(GeneratePoints(new[] { 1.0, 1.0 }, 0.3, 30).Select(p => new DataPoint(p)));
        points.AddRange(GeneratePoints(new[] { 5.0, 5.0 }, 0.4, 30).Select(p => new DataPoint(p)));
        points.AddRange(GeneratePoints(new[] { 9.0, 1.0 }, 0.3, 30).Select(p => new DataPoint(p)));

        var parameters = new IsodataParameters
        {
            DesiredClusters = 3,
            MinClusterSize = 3,
            SplitStdDevThreshold = 0.8,
            MergeDistanceThreshold = 2.0,
            MaxIterations = 30
        };

        Console.WriteLine($"Создано 3 кластера по 30 точек каждый");
        Console.WriteLine("Ожидаем: 3 кластера с центрами около (1,1), (5,5), (9,1)");

        RunClustering(points, parameters);
    }

    static void Test2_Outliers()
    {
        Console.WriteLine("\n=== Тест 2: Устойчивость к выбросам (оптимизированный) ===");

        var points = new List<DataPoint>();

        points.AddRange(GeneratePoints(new[] { 3.0, 3.0 }, 0.5, 80).Select(p => new DataPoint(p)));  // ↓ 0.5 вместо 1.0
        points.AddRange(GeneratePoints(new[] { 10.0, 10.0 }, 0.5, 80).Select(p => new DataPoint(p))); // ↓ 0.5 вместо 1.0

        Random rand = new Random();

        for (int i = 0; i < 4; i++)
        {
            points.Add(new DataPoint(rand.NextDouble() * 5 + 18, rand.NextDouble() * 5 + 18));
        }

        for (int i = 0; i < 3; i++)
        {
            points.Add(new DataPoint(rand.NextDouble() * 5 - 7, rand.NextDouble() * 5 - 7));
        }

        for (int i = 0; i < 3; i++)
        {
            points.Add(new DataPoint(rand.NextDouble() * 3 + 5, rand.NextDouble() * 3 + 15));
        }

        var parameters = new IsodataParameters
        {
            DesiredClusters = 2,
            MinClusterSize = 15,  
            SplitStdDevThreshold = 2.0,
            MergeDistanceThreshold = 3.0,
            MaxIterations = 1000,
            MinClusters = 2,
            MaxClusters = 4,
            MaxSplitPairs = 1,
            ConvergenceThreshold = 0.1
        };

        Console.WriteLine($"Создано: 2 четких кластера по 80 точек + 10 выбросов");
        Console.WriteLine($"Параметры: MinClusterSize={parameters.MinClusterSize}, SplitStdDev={parameters.SplitStdDevThreshold}");
        Console.WriteLine("Ожидаем: 2 кластера, выбросы удалены");

        RunClustering(points, parameters);
    }

    static void Test3_DynamicClusters()
    {
        Console.WriteLine("\n=== Тест 3: Динамическое определение числа кластеров ===");

        var points = new List<DataPoint>();
        var rand = new Random();

        int numClusters = rand.Next(4, 7); // 4-6 кластеров
        Console.WriteLine($"Реально создано кластеров: {numClusters}");

        // 1. Делаем кластеры БОЛЬШЕ РАЗНЕСЁННЫМИ
        for (int i = 0; i < numClusters; i++)
        {
            double centerX = (i + 1) * 5.0; // ↑ 5 вместо 3
            double centerY = (i % 2 == 0) ? 3.0 : 8.0; // ↑ больше разница
            int pointCount = rand.Next(20, 35); // ↑ больше точек

            // Делаем кластеры КОМПАКТНЕЕ
            double range = 0.8; // ↓ меньше разброс

            points.AddRange(GeneratePoints(new[] { centerX, centerY }, range, pointCount)
                          .Select(p => new DataPoint(p)));

            Console.WriteLine($"Кластер {i}: центр ({centerX:F1},{centerY:F1}), точек {pointCount}, радиус {range:F1}");
        }

        var parameters = new IsodataParameters
        {
            DesiredClusters = 2,
            MinClusterSize = 10,

            SplitStdDevThreshold = 0.3,
            MergeDistanceThreshold = 2.5,

            MaxIterations = 1000,
            MaxSplitPairs = 3,
            MinClusters = 2,
            MaxClusters = 10,

            ConvergenceThreshold = 0.05 
        };

        Console.WriteLine($"\nISODATA начинает с DesiredClusters = {parameters.DesiredClusters}");
        Console.WriteLine($"Ключевые параметры:");
        Console.WriteLine($"  SplitStdDevThreshold = {parameters.SplitStdDevThreshold} (низкий → часто делит)");
        Console.WriteLine($"  MergeDistanceThreshold = {parameters.MergeDistanceThreshold}");
        Console.WriteLine($"  MaxClusters = {parameters.MaxClusters}");
        Console.WriteLine("Ожидаем: ISODATA найдет правильное количество кластеров через разделение");

        RunClustering(points, parameters);
    }

    static void RunClustering(List<DataPoint> points, IsodataParameters parameters)
    {
        Console.WriteLine($"\nЗапуск ISODATA с {points.Count} точками...");

        var isodata = new Isodata(parameters);
        var clusters = isodata.Cluster(points);

        PrintClusteringResults(clusters, points, isodata);
    }

    static void PrintClusteringResults(List<Cluster> clusters, List<DataPoint> allPoints, Isodata isodata)
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("РЕЗУЛЬТАТЫ КЛАСТЕРИЗАЦИИ");
        Console.WriteLine(new string('=', 60));

        // 1. Количество найденных кластеров
        Console.WriteLine($"1. Количество найденных кластеров: {clusters.Count}");

        // 2. Список кластеров с детальной информацией
        Console.WriteLine("\n2. Детали кластеров:");
        for (int i = 0; i < clusters.Count; i++)
        {
            var cluster = clusters[i];
            Console.WriteLine($"\n   Кластер {i}:");
            Console.WriteLine($"   • Центроид: [{string.Join(", ", cluster.Centroid.Select(x => x.ToString("F4")))}]");
            Console.WriteLine($"   • Размер: {cluster.Size} точек");

            if (cluster.StdDev != null && cluster.StdDev.Length > 0)
            {
                Console.WriteLine($"   • Стандартное отклонение: [{string.Join(", ", cluster.StdDev.Select(x => x.ToString("F4")))}]");
            }

            // Выводим точки только для небольших кластеров
            if (cluster.Size > 0 && cluster.Size <= 10)
            {
                Console.WriteLine($"   • Точки ({cluster.Size} шт.):");
                foreach (var point in cluster.Points.Take(Math.Min(5, cluster.Size)))
                {
                    Console.WriteLine($"     [{string.Join(", ", point.Features.Select(x => x.ToString("F4")))}]");
                }
                if (cluster.Size > 5)
                    Console.WriteLine($"     ... и ещё {cluster.Size - 5} точек");
            }
            else if (cluster.Size > 10)
            {
                Console.WriteLine($"   • Точки: {cluster.Size} (первые 5):");
                foreach (var point in cluster.Points.Take(5))
                {
                    Console.WriteLine($"     [{string.Join(", ", point.Features.Select(x => x.ToString("F4")))}]");
                }
            }
        }

        // 3. Статистика работы алгоритма
        Console.WriteLine("\n3. Статистика работы алгоритма:");
        Console.WriteLine($"   • Число выполненных итераций: {isodata.TotalIterations}");
        Console.WriteLine($"   • Сходимость: {(isodata.Converged ? "Алгоритм сошелся" : "Достигнут лимит итераций")}");
        Console.WriteLine($"   • Удалено малых кластеров: {isodata.DeletedClustersCount}");
        Console.WriteLine($"   • Операций объединения: {isodata.MergeOperationsCount}");
        Console.WriteLine($"   • Операций разделения: {isodata.SplitOperationsCount}");

        // 4. Качество кластеризации
        Console.WriteLine("\n4. Качество кластеризации:");

        // Общая дисперсия (инерция)
        double totalInertia = 0;
        foreach (var cluster in clusters)
        {
            foreach (var point in cluster.Points)
            {
                double dist = EuclideanDistance(point.Features, cluster.Centroid);
                totalInertia += dist * dist;
            }
        }
        Console.WriteLine($"   • Общая дисперсия (инерция): {totalInertia:F4}");

        // Средний размер кластера
        double avgSize = clusters.Count > 0 ? clusters.Average(c => c.Size) : 0;
        Console.WriteLine($"   • Средний размер кластера: {avgSize:F1}");

        // Размеры кластеров
        if (clusters.Count > 0)
        {
            double minSize = clusters.Min(c => c.Size);
            double maxSize = clusters.Max(c => c.Size);
            Console.WriteLine($"   • Размеры кластеров: min={minSize}, max={maxSize}");
        }

        // Количество нераспределенных точек
        int unclustered = allPoints.Count(p => p.ClusterId == -1);
        if (unclustered > 0)
        {
            Console.WriteLine($"   • Нераспределенных точек: {unclustered}");
        }

        Console.WriteLine(new string('=', 60));
    }

    static double EuclideanDistance(double[] v1, double[] v2)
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

    static IsodataParameters GetParametersFromUser()
    {
        var defaults = new IsodataParameters();

        Console.WriteLine("\nНастройка параметров (Enter для значений по умолчанию):");

        Console.Write($"Желаемое число кластеров [{defaults.DesiredClusters}]: ");
        if (int.TryParse(Console.ReadLine(), out int k) && k > 0)
            defaults.DesiredClusters = k;

        Console.Write($"Мин. размер кластера [{defaults.MinClusterSize}]: ");
        if (int.TryParse(Console.ReadLine(), out int minSize) && minSize > 0)
            defaults.MinClusterSize = minSize;

        Console.Write($"Порог объединения [{defaults.MergeDistanceThreshold:F2}]: ");
        if (double.TryParse(Console.ReadLine(), out double mergeDist) && mergeDist > 0)
            defaults.MergeDistanceThreshold = mergeDist;

        Console.Write($"Порог разделения [{defaults.SplitStdDevThreshold:F2}]: ");
        if (double.TryParse(Console.ReadLine(), out double splitStd) && splitStd > 0)
            defaults.SplitStdDevThreshold = splitStd;

        Console.Write($"Макс. итераций [{defaults.MaxIterations}]: ");
        if (int.TryParse(Console.ReadLine(), out int maxIter) && maxIter > 0)
            defaults.MaxIterations = maxIter;

        return defaults;
    }

    static void SaveClustersToFile(List<Cluster> clusters, string path, Isodata isodata)
    {
        using var writer = new StreamWriter(path);
        writer.WriteLine($"ВСЕГО КЛАСТЕРОВ: {clusters.Count}");
        writer.WriteLine(new string('-', 50));

        for (int i = 0; i < clusters.Count; i++)
        {
            writer.WriteLine($"\nКЛАСТЕР {i}:");
            writer.WriteLine($"  Размер: {clusters[i].Size} точек");
            writer.WriteLine($"  Центроид: {string.Join(" ", clusters[i].Centroid.Select(x => x.ToString("F6")))}");

            if (clusters[i].StdDev != null && clusters[i].StdDev.Length > 0)
            {
                writer.WriteLine($"  Стандартное отклонение: {string.Join(" ", clusters[i].StdDev.Select(x => x.ToString("F6")))}");
            }

            writer.WriteLine("  Точки:");
            foreach (var point in clusters[i].Points)
            {
                writer.WriteLine($"    {string.Join(" ", point.Features.Select(x => x.ToString("F6")))}");
            }
        }

        writer.WriteLine($"\n{new string('-', 50)}");
        writer.WriteLine("СТАТИСТИКА:");
        writer.WriteLine($"  Итераций: {isodata.TotalIterations}");
        writer.WriteLine($"  Сходимость: {(isodata.Converged ? "ДА" : "НЕТ (лимит итераций)")}");
        writer.WriteLine($"  Удалено кластеров: {isodata.DeletedClustersCount}");
        writer.WriteLine($"  Объединений: {isodata.MergeOperationsCount}");
        writer.WriteLine($"  Разделений: {isodata.SplitOperationsCount}");

        double totalInertia = 0;
        foreach (var cluster in clusters)
        {
            foreach (var point in cluster.Points)
            {
                double dist = EuclideanDistance(point.Features, cluster.Centroid);
                totalInertia += dist * dist;
            }
        }
        writer.WriteLine($"  Общая дисперсия: {totalInertia:F6}");
        writer.WriteLine($"  Средний размер: {(clusters.Count > 0 ? clusters.Average(c => c.Size) : 0):F2}");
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