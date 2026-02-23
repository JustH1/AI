using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISODATA
{
    public class IsodataParameters
    {
        public int DesiredClusters { get; set; } = 3;          // K - желаемое число кластеров
        public int MinClusterSize { get; set; } = 5;           // θ_N - минимальный размер кластера
        public double SplitStdDevThreshold { get; set; } = 1.5; // θ_S - порог для разделения
        public double MergeDistanceThreshold { get; set; } = 5.0; // θ_C - порог для объединения
        public int MaxSplitPairs { get; set; } = 1;            // L - макс. пар при разделении
        public int MaxIterations { get; set; } = 1000;          // I - макс. итераций
        public int MinClusters { get; set; } = 2;              // K_min
        public int MaxClusters { get; set; } = 10;             // K_max
        public double ConvergenceThreshold { get; set; } = 0.1; // Порог сходимости
        public bool DebugOutput { get; set; } = false;

    }
}
