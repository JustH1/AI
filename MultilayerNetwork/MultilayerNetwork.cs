using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultilayerNetwork
{
    public class NeuralNetwork
    {
        private readonly List<Layer> _layers;
        public double LearningRate { get; set; }

        public NeuralNetwork(int[] layerSizes, double learningRate = 0.1)
        {
            if (layerSizes.Length < 2)
                throw new ArgumentException("Network must have at least 2 layers");

            _layers = new List<Layer>();
            LearningRate = learningRate;

            for (int i = 1; i < layerSizes.Length; i++)
            {
                _layers.Add(new Layer(layerSizes[i - 1], layerSizes[i]));
            }
        }

        public double[] Forward(double[] input)
        {
            double[] currentActivation = input;

            foreach (var layer in _layers)
            {
                currentActivation = layer.Forward(currentActivation);
            }

            return currentActivation;
        }

        public void Train(double[] input, double[] target)
        {
            double[] prediction = Forward(input);

            //ошибка
            double[] outputGradient = new double[prediction.Length];
            for (int i = 0; i < prediction.Length; i++)
            {
                outputGradient[i] = prediction[i] - target[i];
            }

            //обратно
            double[] currentGradient = outputGradient;
            for (int i = _layers.Count - 1; i >= 0; i--)
            {
                currentGradient = _layers[i].Backward(currentGradient);
            }

            //обновляем веса
            foreach (var layer in _layers)
            {
                layer.UpdateWeights(LearningRate);
            }
        }

        public double CalculateLoss(double[] prediction, double[] target)
        {
            double loss = 0;
            for (int i = 0; i < prediction.Length; i++)
            {
                double error = prediction[i] - target[i];
                loss += error * error;
            }
            return loss / 2;
        }
    }
}
