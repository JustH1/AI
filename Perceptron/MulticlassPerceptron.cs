namespace Perceptron
{
    internal class MulticlassPerceptron
    {
        public int NumberClasses { get; set; }
        public int NumberFeatures { get; set; }
        public double LearningStep { get; set; }
        public List<Perceptron> Perceptrons { get; set; }

        public MulticlassPerceptron(int numberClasses, int numberFeatures, double learningStep)
        {
            NumberClasses = numberClasses;
            NumberFeatures = numberFeatures;
            LearningStep = learningStep;

            Perceptrons = new List<Perceptron>();

            for (int i = 0; i < NumberClasses; i++)
            {
                for (int j = i + 1; j < NumberClasses; j++)
                {
                    Perceptrons.Add(new Perceptron(numberFeatures, learningStep, i, j));
                }
            }
        }
        public void Train(List<DataPoint> trainingData, int maxEpochs, double targetError = 0.005)
        {
            for (int epoch = 0; epoch < maxEpochs; epoch++)
            {
                double totalEpochError = 0;
                int totalSamples = 0;

                foreach (Perceptron perceptron in Perceptrons)
                {
                    int ClassI = perceptron.ClassI;
                    int ClassJ = perceptron.ClassJ;

                    IEnumerable<DataPoint> dataPointsNoMix = trainingData
                        .Where(dp => dp.ClassMark == ClassI || dp.ClassMark == ClassJ)
                        .ToList();

                    Random random = new Random();
                    IEnumerable<DataPoint> dataPointsMix = dataPointsNoMix.OrderBy(dp => random.Next()).ToList();

                    foreach (var data in dataPointsMix)
                    {
                        double error = perceptron.Train(data.Features, data.ClassMark);
                        totalEpochError += Math.Abs(error);
                        totalSamples++;
                    }
                }

                double averageError = totalEpochError / totalSamples;

                if (epoch % 100 == 0)
                {
                    Console.WriteLine($"Epoch {epoch}, Average Error: {averageError:F4}");
                }

                if (averageError <= targetError)
                {
                    Console.WriteLine($"Обучение завершено на эпохе {epoch}. Достигнута ошибка: {averageError:F4}");
                    return;
                }
            }

            Console.WriteLine($"Обучение завершено. Достигнуто максимальное количество эпох: {maxEpochs}");
        }

        public int Predict(double[] features)
        {
            int[] scores = new int[NumberClasses];

            foreach (var perceptron in Perceptrons)
            {
                int output = perceptron.Predict(features);

                scores[output]++;
            }

            int predictedClass = 0;
            int maxVotes = scores[0];

            for (int i = 1; i < NumberClasses; i++)
            {
                if (scores[i] > maxVotes)
                {
                    maxVotes = scores[i];
                    predictedClass = i;
                }
            }

            return predictedClass;
        }
        public void GetWidths()
        {
            Console.WriteLine("Веса:");
            foreach (var item in Perceptrons)
            {
                Console.WriteLine($"Перцептрон для {item.ClassI} : {item.ClassJ}");
                foreach (var width in item.Weights)
                {
                    Console.Write($"{width} : ");
                }
                Console.WriteLine();
            }
        }
    }
}
