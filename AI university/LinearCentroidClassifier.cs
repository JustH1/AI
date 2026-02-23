using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AI_university
{
    //текущий для двух классов
    public class LinearCentroidClassifier
    {
        public Point? FirstCentroid { get; set; }
        public Point? SecondCentroid { get; set; }

        public double A {  get; set; }
        public double B { get; set; }
        public double C { get; set; }

        private bool _isClass1Negative;

        public LinearCentroidClassifier() { }

        public bool Train(List<Point> ClassData1, List<Point> ClassData2)
        {
            try
            {
                FirstCentroid = CalculateCentroid(ClassData1);
                SecondCentroid = CalculateCentroid(ClassData2);

                double vectorX = SecondCentroid.X - FirstCentroid.X;
                double vectorY = SecondCentroid.Y - FirstCentroid.Y;

                Point midPoint = new Point((FirstCentroid.X + SecondCentroid.X) / 2, (FirstCentroid.Y + SecondCentroid.Y) / 2);

                A = vectorX;
                B = vectorY;

                C = -(A * midPoint.X + B * midPoint.Y);


                double checkPosition = A * ClassData1[1].X + B * ClassData1[1].Y + C;
                _isClass1Negative = checkPosition < 1;

                return true;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }

        public Point CalculateCentroid(List<Point> classData)
        {
            double x = 0;
            double y = 0;

            foreach (Point point in classData)
            {
                x += point.X;
                y += point.Y;
            }

            return new Point(x / classData.Count, y / classData.Count);
        }

        public int Classify(Point point)
        {
            double result = A * point.X + B * point.Y + C;

            if (_isClass1Negative)
            {
                return result < 0 ? 1 : 2;
            }
            else
            {
                return result < 0 ? 2 : 1;
            }
        }

        public override string ToString()
        {
            return 
                $"Решающая прямая: {A}x + {B}x + C. " +
                $"Центроиды классов: 1 класс:{FirstCentroid}, 2 класс:{SecondCentroid}. " +
                $"1 класс меньше 0?: {_isClass1Negative}";
        }
    }
}
