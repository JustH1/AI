namespace MultilayerNetwork
{
    public class Layer
    {
        public int InputSize { get; }
        public int OutputSize { get; }

        public double[,] Weights { get; private set; }
        public double[] Biases { get; private set; }

        private double[] _input;
        private double[] _z;
        private double[] _output;

        private double[,] _gradWeights;
        private double[] _gradBiases;

        public Layer(int inputSize, int outputSize)
        {
            InputSize = inputSize;
            OutputSize = outputSize;

            Weights = new double[outputSize, inputSize];
            Biases = new double[outputSize];
            InitializeParameters();

            _gradWeights = new double[outputSize, inputSize];
            _gradBiases = new double[outputSize];
        }

        private void InitializeParameters()
        {
            var random = new Random();
            double scale = Math.Sqrt(2.0 / InputSize);

            for (int i = 0; i < OutputSize; i++)
            {
                for (int j = 0; j < InputSize; j++)
                {
                    Weights[i, j] = random.NextDouble() * scale - scale / 2;
                }
                Biases[i] = 0.1;
            }
        }

        public double[] Forward(double[] input)
        {
            if (input.Length != InputSize)
                throw new ArgumentException("Input size mismatch");

            _input = input;
            _z = new double[OutputSize];
            _output = new double[OutputSize];

            for (int i = 0; i < OutputSize; i++)
            {
                _z[i] = Biases[i];
                for (int j = 0; j < InputSize; j++)
                {
                    _z[i] += Weights[i, j] * input[j];
                }
                _output[i] = Sigmoid(_z[i]);
            }

            return _output;
        }

        public double[] Backward(double[] gradientNext)
        {
            if (gradientNext.Length != OutputSize) { throw new ArgumentException("Gradient size mismatch"); }

            //локальный градиент для i нейрона 
            double[] localGradient = new double[OutputSize];
            for (int i = 0; i < OutputSize; i++)
            {
                double sigmoidDerivative = _output[i] * (1 - _output[i]);
                localGradient[i] = gradientNext[i] * sigmoidDerivative;
            }

            //градиент для весов (что потом отнимем от текущего веса Wij -= learningRate * localGradient[i] * _input[j])
            for (int i = 0; i < OutputSize; i++)
            {
                for (int j = 0; j < InputSize; j++)
                {
                    _gradWeights[i, j] = localGradient[i] * _input[j];
                }
            }

            //для свободного
            for (int i = 0; i < OutputSize; i++)
            {
                _gradBiases[i] = localGradient[i];
            }

            //вычисляем полный локальный градиент чтобы отдать его предыдущему слою. Т.е на предыдущий
            //пойдёт уже готовая сумма по всем нейронам этого слоя
            double[] gradientPrev = new double[InputSize];
            for (int j = 0; j < InputSize; j++)
            {
                gradientPrev[j] = 0;
                for (int i = 0; i < OutputSize; i++)
                {
                    gradientPrev[j] += Weights[i, j] * localGradient[i];
                }
            }

            return gradientPrev;
        }

        public void UpdateWeights(double learningRate)
        {
            for (int i = 0; i < OutputSize; i++)
            {
                for (int j = 0; j < InputSize; j++)
                {
                    Weights[i, j] -= learningRate * _gradWeights[i, j];
                }
            }

            for (int i = 0; i < OutputSize; i++)
            {
                Biases[i] -= learningRate * _gradBiases[i];
            }
        }

        private double Sigmoid(double x)
        {
            return 1.0 / (1.0 + Math.Exp(-x));
        }
    }
}
