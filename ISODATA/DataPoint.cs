using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISODATA
{
    public class DataPoint
    {
        public double[] Features { get; set; }
        public int ClusterId { get; set; } = -1;

        public DataPoint(params double[] features)
        {
            Features = features;
        }

        public override string ToString() => $"({string.Join(", ", Features)})";
    }
}
