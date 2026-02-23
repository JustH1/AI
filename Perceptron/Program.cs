using System.Drawing;
using System.Xml.Schema;

namespace Perceptron
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] targetFeatures1 = { 2.0, 2.0 }; // Класс 0
            double[] range1 = { 0.5, 0.5 };

            double[] targetFeatures2 = { 5.0, 5.0 }; // Класс 1  
            double[] range2 = { 0.5, 0.5 };

            double[] targetFeatures3 = { 8.0, 8.0 }; // Класс 2
            double[] range3 = { 0.5, 0.5 };



            int numberClasses = 3;
            int numberFeatures = 2;
            double learningRate = 0.01;
            int epochs = 40000;

            int samplesPerClass = 100;

            List<DataPoint> class0Data = GenerateGeneralSelection(targetFeatures1, range1, 0, samplesPerClass);
            List<DataPoint> class1Data = GenerateGeneralSelection(targetFeatures2, range2, 1, samplesPerClass);
            List<DataPoint> class2Data = GenerateGeneralSelection(targetFeatures3, range3, 2, samplesPerClass);


            List<DataPoint> trainingData = new List<DataPoint>();
            trainingData.AddRange(class0Data);
            trainingData.AddRange(class1Data);
            trainingData.AddRange(class2Data);


            Random rnd = new Random();
            trainingData = trainingData.OrderBy(x => rnd.Next()).ToList();

            MulticlassPerceptron multiclassPerceptron = new MulticlassPerceptron(numberClasses, numberFeatures, learningRate);

            multiclassPerceptron.Train(trainingData, epochs);

            multiclassPerceptron.GetWidths();

            Console.WriteLine("\nТестирование обученной модели:");
            TestModel(multiclassPerceptron, trainingData.GetRange(0, 20));

        }

        static void TestModel(MulticlassPerceptron model, List<DataPoint> testData)
        {
            int correct = 0;
            foreach (var data in testData)
            {
                var perceptron = model.Perceptrons[0];
                double z = perceptron.ComputeWeightsSum(data.Features);
                double output = perceptron.ComputeOutput(data.Features);
                int prediction = model.Predict(data.Features);

                bool isCorrect = prediction == data.ClassMark;
                if (isCorrect) correct++;

                Console.WriteLine($"Точка: [{data.Features[0]:F1}, {data.Features[1]:F1}], "
                    + $"Z = {z:F4}, Output = {output:F4}, "
                    + $"Ожидаемый: {data.ClassMark}, Предсказанный: {prediction} {(isCorrect ? "true" : "false")}");
            }
            double accuracy = (double)correct / testData.Count * 100;
            Console.WriteLine($"\nТочность: {accuracy:F2}%");
        }

        static List<DataPoint> GenerateGeneralSelection(double[] targetFeaturesVector, double[] rangeVector, int classMark, int count)
        {
            List<DataPoint> dataPoints = new List<DataPoint>();
            Random random = new Random();

            for (int i = 0; i < count; i++)
            {
                double[] features = new double[targetFeaturesVector.Length];

                for (int j = 0; j < targetFeaturesVector.Length; j++)
                {
                    double min = targetFeaturesVector[j] - rangeVector[j];
                    double max = targetFeaturesVector[j] + rangeVector[j];
                    features[j] = random.NextDouble() * (max - min) + min;
                }

                dataPoints.Add(new DataPoint(features, classMark));
            }

            return dataPoints;
        }
    }
}


