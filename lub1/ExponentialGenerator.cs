using System;
using System.Collections.Generic;
using System.Linq;

namespace ModelingLab1
{
    public class ExponentialGenerator
    {
        private readonly Random _random;

        // Чтобы числа были "свои" — меняем seed
        public ExponentialGenerator(int seed = 42)
        {
            _random = new Random(seed);
        }

        public List<double> GenerateSample(double lambda, int sampleSize)
        {
            var sample = new List<double>(sampleSize);
            for (int i = 0; i < sampleSize; i++)
            {
                double uniform = _random.NextDouble();
                double x = -Math.Log(1.0 - uniform) / lambda;
                sample.Add(x);
            }
            return sample;
        }

        public List<double> GenerateSampleApprox(double lambda, int sampleSize)
        {
            var sample = new List<double>(sampleSize);

            for (int i = 0; i < sampleSize; i++)
            {
                double u = _random.NextDouble();
                double x = u / lambda; // приближение
                sample.Add(x);
            }

            return sample;
        }

        public double CalculateMean(IReadOnlyList<double> data)
        {
            double sum = 0.0;
            for (int i = 0; i < data.Count; i++)
                sum += data[i];
            return sum / data.Count;
        }

        public double CalculateVariance(IReadOnlyList<double> data, double mean)
        {
            double sumSq = 0.0;
            for (int i = 0; i < data.Count; i++)
            {
                double diff = data[i] - mean;
                sumSq += diff * diff;
            }
            return sumSq / data.Count;
        }

        public double CalculateStdDev(double variance)
        {
            return Math.Sqrt(variance);
        }

        public KolmogorovResult CalculateKolmogorov(IReadOnlyList<double> data, double lambda)
        {
            double[] sorted = data.OrderBy(x => x).ToArray();
            int n = sorted.Length;
            double dPlus = 0.0;
            double dMinus = 0.0;

            for (int i = 0; i < n; i++)
            {
                double x = sorted[i];
                double theoreticalCdf = 1.0 - Math.Exp(-lambda * x);
                double empiricalRight = (double)(i + 1) / n;
                double empiricalLeft = (double)i / n;

                dPlus = Math.Max(dPlus, empiricalRight - theoreticalCdf);
                dMinus = Math.Max(dMinus, theoreticalCdf - empiricalLeft);
            }

            double d = Math.Max(dPlus, dMinus);
            double k = d * Math.Sqrt(n);
            return new KolmogorovResult(d, k);
        }
        public ChiSquareResult CalculatePearson(
    IReadOnlyList<double> data,
    double lambda,
    int bins)
        {
            double min = 0;
            double max = data.Max();

            double width = max / bins;

            int[] observed = new int[bins];

            // наблюдаемые частоты
            foreach (double x in data)
            {
                int idx = (int)(x / width);

                if (idx >= bins)
                    idx = bins - 1;

                observed[idx]++;
            }

            double chi2 = 0;

            // считаем χ²
            for (int i = 0; i < bins; i++)
            {
                double left = i * width;
                double right = (i + 1) * width;

                double p;

                // последний карман
                if (i == bins - 1)
                {
                    p = Math.Exp(-lambda * left);
                }
                else
                {
                    double F1 = 1 - Math.Exp(-lambda * left);
                    double F2 = 1 - Math.Exp(-lambda * right);

                    p = F2 - F1;
                }

                double expected = data.Count * p;

                if (expected > 0)
                {
                    chi2 += Math.Pow(
                        observed[i] - expected,
                        2) / expected;
                }
            }

            return new ChiSquareResult(chi2);
        }
        public struct ChiSquareResult
        {
            public double Chi2 { get; }

            public ChiSquareResult(double chi2)
            {
                Chi2 = chi2;
            }
        }
        public double CalculatePValue(double k)
        {
            if (k <= 0.0) return 1.0;
            double sum = 0.0;
            for (int j = 1; j <= 100; j++)
            {
                double term = Math.Exp(-2.0 * j * j * k * k);
                if (j % 2 == 1)
                    sum += term;
                else
                    sum -= term;
                if (term < 1e-12) break;
            }
            double p = 2.0 * sum;
            return Math.Max(0.0, Math.Min(1.0, p));
        }

        public double GetCriticalValue(double alpha)
        {
            double left = 0.0;
            double right = 5.0;
            while (CalculatePValue(right) > alpha && right < 50.0)
                right *= 2.0;

            for (int i = 0; i < 100; i++)
            {
                double mid = (left + right) / 2.0;
                if (CalculatePValue(mid) > alpha)
                    left = mid;
                else
                    right = mid;
            }
            return (left + right) / 2.0;
        }
        public double GetPearsonCritical(int bins)
        {
            // степени свободы:
            // r = bins -1 -1
            // (минус параметр λ)

            switch (bins)
            {
                case 5:
                    return 7.815;

                case 10:
                    return 15.507;

                case 20:
                    return 30.144;

                case 50:
                    return 66.339;

                default:
                    return 0;
            }
        }
        public bool IsRejected(double k, double criticalValue)
        {
            return k > criticalValue;
        }
    }

    public struct KolmogorovResult
    {
        public double D { get; }
        public double K { get; }
        public KolmogorovResult(double d, double k)
        {
            D = d;
            K = k;
        }
    }
}