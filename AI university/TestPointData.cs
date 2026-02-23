using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI_university
{
    internal class TestPointData
    {
        public double X { get; set; }
        public double Y { get; set; }
        public int CurrentClass { get; set; }
        public TestPointData(double x, double y, int currentClass)
        {
            X = x; 
            Y = y;
            CurrentClass = currentClass;
        }
    }
}
