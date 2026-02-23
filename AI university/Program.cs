using AI_university;

namespace SimpleLinearClassifier
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Point> firstClass = new List<Point>()
            {
                new Point(1, 1),
                new Point(2, 1),
                new Point(1, 2),
                new Point(2, 2),
                new Point(1.5, 1.5)
            };

            List<Point> secondClass = new List<Point>()
            {
                new Point(4, 4),
                new Point(5, 4),
                new Point(4, 5),
                new Point(5, 5),
                new Point(4.5, 4.5)
            };

            LinearCentroidClassifier centroidClassifier = new LinearCentroidClassifier();

            centroidClassifier.Train(firstClass, secondClass);
            Console.WriteLine(centroidClassifier);

            List<TestPointData> testData = new List<TestPointData>()
            {
                new TestPointData(1, 1, 1),
                new TestPointData(2, 2, 1),
                new TestPointData(4.5, 4.5, 2),
                new TestPointData(5, 4, 2)
            };

            TestClassifier(centroidClassifier, testData);
        }
        public static void TestClassifier(LinearCentroidClassifier classifier, List<TestPointData> testPointData)
        {
            int correct = 0;

            foreach (TestPointData item in testPointData)
            {
                int selectedClass = classifier.Classify(new Point(item.X, item.Y));

                if (selectedClass == item.CurrentClass)
                {
                    correct++;
                }
            }
            Console.WriteLine($"Верно классифицировано {correct} из {testPointData.Count} точек.");
        }
    }
}