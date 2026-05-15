using NCalc;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Practice
{
    public partial class FormMethod2 : Form
    {
        public FormMethod2()
        {
            InitializeComponent();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void returnButton_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void FormMethod2_Load(object sender, EventArgs e)
        {
            LoadFunctions();
        }
        
        double Evaluate(string expr, double x)
        {
            Expression e = new Expression(expr);
            e.Parameters["x"] = x;

            double result = Convert.ToDouble(e.Evaluate());

            if (double.IsNaN(result) || double.IsInfinity(result))
                throw new Exception($"Функция не определена при x = {x}");

            return result;
        }
        double Secant(string func, double a, double b, double eps = 0.0001, int maxIter = 100)
        {
            double x0 = a;
            double x1 = b;

            for (int i = 0; i < maxIter; i++)
            {
                double f0 = Evaluate(func, x0);
                double f1 = Evaluate(func, x1);

                if (Math.Abs(f1 - f0) < 1e-12)
                    throw new Exception("Метод неустойчив (деление на ~0)");

                double x2 = x1 - f1 * (x1 - x0) / (f1 - f0);

                if (double.IsNaN(x2) || double.IsInfinity(x2))
                    throw new Exception("Развал вычислений (NaN/Infinity)");

                if (Math.Abs(x2 - x1) < eps)
                    return x2;

                x0 = x1;
                x1 = x2;
            }

            throw new Exception("Превышено число итераций");
        }
        void DrawChart(string func, double minX, double maxX)
        {
            chart1.Series.Clear();
            var series = chart1.Series.Add("f(x)");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

            for (double x = minX; x <= maxX; x += 0.1)
            {
                try
                {
                    double y = Evaluate(func, x);

                    if (!double.IsNaN(y) && !double.IsInfinity(y))
                        series.Points.AddXY(x, y);
                }
                catch
                {
                    // пропускаем разрывы
                }
            }

            chart1.ChartAreas[0].AxisX.Crossing = 0;
            chart1.ChartAreas[0].AxisY.Crossing = 0;
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {

            try
            {
                string func = comboBox1.Text;

                double a = double.Parse(textBoxA.Text);
                double b = double.Parse(textBoxB.Text);

               
                if (Math.Abs(a) > 1e6 || Math.Abs(b) > 1e6)
                {
                    MessageBox.Show("Слишком большой диапазон");
                    return;
                }

                double fa = Evaluate(func, a);
                double fb = Evaluate(func, b);

                if (double.IsNaN(fa) || double.IsNaN(fb) || double.IsInfinity(fa) || double.IsInfinity(fb))
                {
                    MessageBox.Show("Функция не определена на границах интервала");
                    return;
                }

                if (fa * fb > 0)
                {
                    MessageBox.Show("На интервале нет гарантии корня");
                    return;
                }

                double step;

                if (string.IsNullOrWhiteSpace(textBoxStep.Text))
                {
                    step = (b - a) / 100.0; // авто
                }
                else
                {
                    step = double.Parse(textBoxStep.Text);
                }

                if (step <= 0 || step > (b - a))
                {
                    MessageBox.Show("Некорректный шаг");
                    return;
                }

                var intervals = FindIntervals(func, a, b, step);

                if (intervals.Count == 0)
                {
                    MessageBox.Show("Корни не найдены");
                    return;
                }

                List<double> roots = new List<double>();

                foreach (var interval in intervals)
                {
                    double root = Secant(func, interval.Item1, interval.Item2);
                    roots.Add(root);
                }


                answerLabel.Text = "Корни:\n";
                foreach (var r in roots)
                {
                    answerLabel.Text += r.ToString("F6") + "\n";
                }

                DrawChart(func, a - 5, b + 5);

                SaveFunction(func);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void SaveFunction(string func)
        {
            if (!comboBox1.Items.Contains(func))
            {
                comboBox1.Items.Add(func);
                File.AppendAllText("functions.txt", func + Environment.NewLine);
            }
        }

        void LoadFunctions()
        {
            if (File.Exists("functions.txt"))
            {
                var lines = File.ReadAllLines("functions.txt");
                comboBox1.Items.AddRange(lines);
            }
        }

        List<(double, double)> FindIntervals(string func, double a, double b, double step = 0.5)
        {
            List<(double, double)> intervals = new List<(double, double)>();

            double x = a;

            while (x < b)
            {
                double xNext = x + step;

                try
                {
                    double f1 = Evaluate(func, x);
                    double f2 = Evaluate(func, xNext);

                    if (f1 * f2 < 0)
                    {
                        intervals.Add((x, xNext));
                    }
                }
                catch
                {
                    // пропускаем разрывы
                }

                x = xNext;
            }

            return intervals;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
