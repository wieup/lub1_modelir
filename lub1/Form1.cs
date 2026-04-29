using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ModelingLab1
{
    public partial class Form1 : Form
    {
        private ExponentialGenerator _generator;

        public Form1()
        {
            InitializeComponent();
            _generator = new ExponentialGenerator(seed: 12345);
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            dgvSample.Columns.Clear();
            dgvSample.Columns.Add("Index", "№");
            dgvSample.Columns.Add("Value", "x");
            dgvSample.Columns[0].Width = 60;
            dgvSample.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
                                
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            bool useApprox = false;
            if (!ReadInputs(out double lambda, out int n, out int bins, out double alpha))
                return;

            var sample = useApprox
                ? _generator.GenerateSampleApprox(lambda, n)
                : _generator.GenerateSample(lambda, n);
            DisplaySample(sample);

            double expMean = _generator.CalculateMean(sample);
            double expVar = _generator.CalculateVariance(sample, expMean);
            double expStd = _generator.CalculateStdDev(expVar);

            double theoMean = 1.0 / lambda;
            double theoVar = 1.0 / (lambda * lambda);
            double theoStd = 1.0 / lambda;

            lblExpMeanValue.Text = Format(expMean);
            lblExpVarianceValue.Text = Format(expVar);
            lblExpStdValue.Text = Format(expStd);
            lblTheoMeanValue.Text = Format(theoMean);
            lblTheoVarianceValue.Text = Format(theoVar);
            lblTheoStdValue.Text = Format(theoStd);

            DrawHistogram(sample, bins);
            DrawPearsonChart(sample, lambda, bins);


            var kolmResult = _generator.CalculateKolmogorov(sample, lambda);
            var pearsonResult = _generator.CalculatePearson(sample, lambda, bins);

            double chiCrit =
            _generator.GetPearsonCritical(bins);

            string pearsonVerdict =
            pearsonResult.Chi2 < chiCrit
            ? "H0 не отвергается"
            : "H0 отвергается";
            lblDValue.Text = Format(kolmResult.D);
            lblKValue.Text = Format(kolmResult.K); 

            txtKolmogorov.Text = BuildDecisionText(kolmResult, alpha);
            txtKolmogorov.Text =
                BuildDecisionText(kolmResult, alpha)

                + "\r\n\r\nПирсон:\r\n"

                + "χ² = "
                + pearsonResult.Chi2.ToString("F4")

                + "\r\nχ²кр = "
                + chiCrit.ToString("F4")

                + "\r\nВывод: "
                + pearsonVerdict;
        }
        private void DrawPearsonChart(IReadOnlyList<double> data, double lambda, int bins)
        {
            chartPearson.Series.Clear();

            var area = chartPearson.ChartAreas[0];
            area.AxisX.Title = "Интервалы";
            area.AxisY.Title = "Частоты";

            if (data == null || data.Count == 0)
                return;

            double min = data.Min();
            double max = data.Max();

            if (Math.Abs(max - min) < 1e-12)
                max = min + 1e-6;

            double width = (max - min) / bins;
            int[] observed = new int[bins];
            int n = data.Count;

            // Наблюдаемые частоты
            foreach (double x in data)
            {
                int index = (int)((x - min) / width);
                if (index < 0) index = 0;
                if (index >= bins) index = bins - 1;
                observed[index]++;
            }

            var observedSeries = new Series("Наблюдаемые")
            {
                ChartType = SeriesChartType.Column,
                BorderWidth = 1
            };

            var expectedSeries = new Series("Теоретические")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 2
            };

            for (int i = 0; i < bins; i++)
            {
                double left = min + i * width;
                double right = left + width;
                double center = (left + right) / 2.0;

                // F(x) = 1 - exp(-lambda*x)
                double p = (1.0 - Math.Exp(-lambda * right)) - (1.0 - Math.Exp(-lambda * left));
                double expected = n * p;

                observedSeries.Points.AddXY(center, observed[i]);
                expectedSeries.Points.AddXY(center, expected);
            }

            chartPearson.Series.Add(observedSeries);
            chartPearson.Series.Add(expectedSeries);

            chartPearson.Titles.Clear();
            chartPearson.Titles.Add("Критерий Пирсона");
        }




        private void btnResearchN_Click(object sender, EventArgs e)
        {
            if (!ReadInputs(out double lambda, out int baseN, out int bins, out double alpha))
                return;

            int[] sizes = { 100, 500, 1000, 5000 };
            double critValue = _generator.GetCriticalValue(alpha);
            var sb = new StringBuilder();

            sb.AppendLine(" Исследование влияния объёма выборки ");
            sb.AppendLine($"α = {alpha:F3}, Kкр = {critValue:F4}");
            sb.AppendLine("n\tD\t\tK\t\tp-value\t\tРешение");

            foreach (int size in sizes)
            {
                var sample = _generator.GenerateSample(lambda, size);
                var res = _generator.CalculateKolmogorov(sample, lambda);
                double p = _generator.CalculatePValue(res.K);
                string verdict = _generator.IsRejected(res.K, critValue) ? "H0 отвергается" : "H0 не отвергается";
                sb.AppendLine($"{size}\t{res.D:F6}\t{res.K:F6}\t{p:F6}\t{verdict}");
            }

            txtResearch.Text = sb.ToString();
        }

        private void btnResearchBins_Click(object sender, EventArgs e)
        {
            if (!ReadInputs(out double lambda, out int n, out int bins, out double alpha))
                return;

            int[] binsValues = { 5, 10, 20, 50 };
            double critValue = _generator.GetCriticalValue(alpha);
            var sb = new StringBuilder();

            sb.AppendLine(" Исследование влияния числа интервалов ");
            sb.AppendLine($"Фиксировано: λ = {lambda}, n = {n}, α = {alpha:F3}");
            sb.AppendLine("bins\tD\t\tK\t\tp-value\t\tРешение");
            sb.AppendLine(new string('-', 70));

            foreach (int b in binsValues)
            {
                // Генерируем новую выборку для каждого bins
                var sample = _generator.GenerateSample(lambda, n);
                var res = _generator.CalculateKolmogorov(sample, lambda);
                double p = _generator.CalculatePValue(res.K);
                string verdict = _generator.IsRejected(res.K, critValue) ? "H0 отвергается" : "H0 не отвергается";
                sb.AppendLine($"{b}\t\t{res.D:F6}\t{res.K:F6}\t{p:F6}\t{verdict}");
            }

            sb.AppendLine();
            sb.AppendLine("Вывод: Значения D и K незначительно варьируются из-за случайности выборки,");
            sb.AppendLine("но решение одинаково для всех bins. Критерий Колмогорова не зависит");
            sb.AppendLine("от числа интервалов гистограммы, так как использует функцию распределения.");

            txtResearch.Text = sb.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvSample.Rows.Clear();
            chartHistogram.Series.Clear();
            ClearResults();
            txtResearch.Clear();
        }

        private bool ReadInputs(out double lambda, out int n, out int bins, out double alpha)
        {
            lambda = 0; n = 0; bins = 0; alpha = 0;

            string lambdaText = txtLambda.Text.Trim().Replace(',', '.');
            if (!double.TryParse(lambdaText, NumberStyles.Float, CultureInfo.InvariantCulture, out lambda) || lambda <= 0)
            { ShowError("λ > 0 (введите число, например 1 или 1,5)"); return false; }

            if (!int.TryParse(txtSampleSize.Text.Trim(), out n) || n < 2)
            { ShowError("n >= 2 (целое число)"); return false; }

            if (!int.TryParse(txtBins.Text.Trim(), out bins) || bins < 1)
            { ShowError("bins >= 1 (целое число)"); return false; }

            string alphaText = txtAlpha.Text.Trim().Replace(',', '.');
            if (!double.TryParse(alphaText, NumberStyles.Float, CultureInfo.InvariantCulture, out alpha) || alpha <= 0 || alpha >= 1)
            { ShowError("0 < α < 1 (например 0,05 или 0.05)"); return false; }

            if (bins > n)
            { ShowError("bins не может быть больше n"); return false; }

            return true;
        }

        private void ShowError(string msg)
        {
            MessageBox.Show($"Ошибка ввода: {msg}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private string Format(double value) => value.ToString("F6", CultureInfo.InvariantCulture);

        private void DisplaySample(IReadOnlyList<double> sample)
        {
            dgvSample.Rows.Clear();
            int showCount = Math.Min(sample.Count, 100);
            for (int i = 0; i < showCount; i++)
                dgvSample.Rows.Add(i + 1, Format(sample[i]));
            if (sample.Count > showCount)
                dgvSample.Rows.Add(showCount + 1, $"Показано {showCount} из {sample.Count}");
        }

        private void DrawHistogram(IReadOnlyList<double> data, int bins)
        {
            chartHistogram.Series.Clear();
            var area = chartHistogram.ChartAreas[0];
            area.AxisX.Title = "x";
            area.AxisY.Title = "f*(x)";

            if (data.Count == 0) return;

            double min = data.Min();
            double max = data.Max();
            if (Math.Abs(max - min) < 1e-12) max = min + 1e-6;

            double width = (max - min) / bins;
            int[] counts = new int[bins];

            foreach (double val in data)
            {
                int idx = (int)((val - min) / width);
                if (idx >= bins) idx = bins - 1;
                if (idx < 0) idx = 0;
                counts[idx]++;
            }

            var series = new Series("Экспериментальная плотность")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.SteelBlue,
                BorderWidth = 1
            };

            for (int i = 0; i < bins; i++)
            {
                double left = min + i * width;
                double right = left + width;
                double center = (left + right) / 2.0;
                double density = counts[i] / (data.Count * width);
                series.Points.AddXY(center, density);
            }
            chartHistogram.Series.Add(series);
        }

        private string BuildDecisionText(KolmogorovResult res, double alpha)
        {
            double crit = _generator.GetCriticalValue(alpha);
            double p = _generator.CalculatePValue(res.K);
            bool reject = _generator.IsRejected(res.K, crit);
            string verdict = reject ? "H0 отвергается" : "Нет оснований отвергнуть H0";
            return $"H0: выборка ~ Exp(λ)\nα = {alpha:F3}, Kкр = {crit:F6}\nD = {res.D:F6}, K = {res.K:F6}, p ≈ {p:F6}\nВывод: {verdict}";
        }

        private void ClearResults()
        {
            lblExpMeanValue.Text = "-";
            lblExpVarianceValue.Text = "-";
            lblExpStdValue.Text = "-";
            lblTheoMeanValue.Text = "-";
            lblTheoVarianceValue.Text = "-";
            lblTheoStdValue.Text = "-";
            lblDValue.Text = "-";
            lblKValue.Text = "-";
            txtKolmogorov.Text = "Здесь будет результат критерия Колмогорова после генерации.";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}