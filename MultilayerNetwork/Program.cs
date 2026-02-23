namespace MultilayerNetwork
{
    internal class Program
    {
        static void Main()
        {
            var network = new NeuralNetwork(new[] { 2, 3, 1 }, learningRate: 0.6);

            double[][] inputs = new double[][] {
                new double[] {0, 0},
                new double[] {0, 1},
                new double[] {1, 0},
                new double[] {1, 1}
            };

            double[][] targets = new double[][] {
                new double[] {0},
                new double[] {1},
                new double[] {1},
                new double[] {0}
            };

            for (int epoch = 0; epoch < 40000; epoch++)
            {
                double totalLoss = 0;

                for (int i = 0; i < inputs.Length; i++)
                {
                    network.Train(inputs[i], targets[i]);
                    double[] prediction = network.Forward(inputs[i]);
                    totalLoss += network.CalculateLoss(prediction, targets[i]);
                }

                if (epoch % 100 == 0)
                {
                    double error = totalLoss / inputs.Length;

                    Console.WriteLine($"Epoch {epoch}, Loss: {error:F6}");

                    if (error < 0.001)
                    {
                        break;
                    }
                    
                }
            }

            Console.WriteLine("\nTesting:");
            for (int i = 0; i < inputs.Length; i++)
            {
                double[] prediction = network.Forward(inputs[i]);
                Console.WriteLine($"Input: [{inputs[i][0]}, {inputs[i][1]}] -> Output: {prediction[0]:F4}, Expected: {targets[i][0]}");
            }
        }
    }
}
