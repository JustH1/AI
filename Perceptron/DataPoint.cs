using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perceptron
{
    public class DataPoint
    {
        public double[] Features { get; set; }
        public int ClassMark {  get; set; }
        public DataPoint(double[] features, int classMark) 
        {
            Features = features;
            ClassMark = classMark;
        }
    }
}
