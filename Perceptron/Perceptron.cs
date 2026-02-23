using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Perceptron
{
    internal class Perceptron
    {
        public int ClassI { get; set; }
        public int ClassJ { get; set; }
        public double[] Weights { get; set; }
        public double LearningStep { get; set; }

        public Perceptron(int featuresCount, double learningStep, int classIMark, int classJMark)
        {
            ClassI = classIMark;
            ClassJ = classJMark;
            LearningStep = learningStep;

            Weights = new double[featuresCount + 1];

            Random random = new Random();

            for (int i = 0; i < Weights.Length; i++)
            {
                Weights[i] = random.NextDouble() * 2 - 1;
            }
        }

        private double F(double z) // f(z)
        {
            return 1.0 / (1.0 + Math.Exp(-z));
        }

        private double FDerivative(double z) // f'(z) 
        {
            double FResult = F(z);

            return FResult * (1 - FResult);
        }
        public double ComputeWeightsSum(double[] features)// z
        {
            double sum = Weights[0];

            for (int i = 0; i < features.Length; i++)
            {
                sum += Weights[i + 1] * features[i];
            }

            return sum;
        }

        public double ComputeOutput(double[] x)
        {
            double result = ComputeWeightsSum(x);
            return F(result);
        }
        public int Predict(double[] features)
        {
            return ComputeOutput(features) >= 0.5 ? ClassI : ClassJ;
        }

        // 1/2 * (error - target)^2
        private double Error(double predict, double target)
        {
            return 0.5 * Math.Pow(predict - target, 2);
        }

        public double ErrorDerivative(double predict, double target)
        {
            return predict - target;
        }

        // возвращает текущую ошибку
        // dE/dW = dE/f(z) * df(z)/dz * dz/dWi
        public double Train(double[] features, int target)
        {
            double output = ComputeOutput(features);
            double weightsSum = ComputeWeightsSum(features);

            double targetValue = target == ClassI ? 1.0 : 0.0;

            double error = Error(output, targetValue);

            // градиент поэтапно
            double errorDerivative = ErrorDerivative(output, targetValue);

            double fDerivative = FDerivative(weightsSum);

            Weights[0] -= LearningStep * errorDerivative * fDerivative;

            for (int i = 0; i < features.Length; i++)
            {
                Weights[i + 1] -= LearningStep * errorDerivative * fDerivative * features[i];
            }

            return error;
        }
    }
}
