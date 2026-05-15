using NCalc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Practice
{
    public partial class FormMethod4 : Form
    {
        public FormMethod4()
        {
            InitializeComponent();
        }

        double Evaluate(string func, double x)
        {
            try
            {
                Expression exp = new Expression(func);
                exp.Parameters["x"] = x;
                return Convert.ToDouble(exp.Evaluate());
            }
            catch
            {
                return double.NaN;
            }
        }
        private void returnButton_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FormMethod4_Load(object sender, EventArgs e)
        {

        }
        double Iteration(string func, double x0, double lambda = 0.01, double eps = 1e-6, int maxIter = 1000)
        {
            double x = x0;

            for (int i = 0; i < maxIter; i++)
            {
                double fx = Evaluate(func, x);

                if (double.IsNaN(fx))
                    throw new Exception();

                double xNext = x - lambda * fx;

                if (Math.Abs(xNext - x) < eps)
                    return xNext;

                x = xNext;
            }

            throw new Exception("Метод итерации не сошёлся");
        }

        double Secant(string func, double a, double b, double eps = 1e-6, int maxIter = 100)
        {
            double x0 = a;
            double x1 = b;

            for (int i = 0; i < maxIter; i++)
            {
                double f0 = Evaluate(func, x0);
                double f1 = Evaluate(func, x1);

                if (Math.Abs(f1 - f0) < 1e-10)
                    throw new Exception();

                double x2 = x1 - f1 * (x1 - x0) / (f1 - f0);

                if (Math.Abs(x2 - x1) < eps)
                    return x2;

                x0 = x1;
                x1 = x2;
            }

            throw new Exception();
        }

        List<(double, double)> FindIntervals(string func, double a, double b, double step)
        {
            List<(double, double)> intervals = new List<(double, double)>();

            double x = a;
            double eps = 1e-3;

            while (x < b)
            {
                double xNext = x + step;

                double f1 = Evaluate(func, x);
                double f2 = Evaluate(func, xNext);

                if (!double.IsNaN(f1) && !double.IsNaN(f2))
                {
                    if (Math.Abs(f1) < eps)
                        intervals.Add((x, xNext));

                    if (f1 * f2 < 0)
                        intervals.Add((x, xNext));
                }

                x = xNext;
            }

            return intervals;
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            try
            {
                string func = comboBox1.Text.Trim();

                double a = double.Parse(textBoxA.Text);
                double b = double.Parse(textBoxB.Text);

                double step = string.IsNullOrWhiteSpace(textBoxLambda.Text)
                    ? (b - a) / 200.0
                    : double.Parse(textBoxLambda.Text);

                double lambda = string.IsNullOrWhiteSpace(textBoxLambda.Text)
                    ? 0.01
                    : double.Parse(textBoxLambda.Text);

                if (step <= 0 || step > (b - a))
                {
                    MessageBox.Show("Некорректный шаг");
                    return;
                }
                double test = Evaluate(func, 1);


                if (!double.IsNaN(test) && !double.IsInfinity(test))
                {
                    if (!comboBox1.Items.Contains(func))
                    {
                        comboBox1.Items.Add(func);

                        string path = Application.StartupPath + "\\functions.txt";

                        if (!System.IO.File.Exists(path) ||
                            !System.IO.File.ReadAllLines(path).Contains(func))
                        {
                            System.IO.File.AppendAllText(path, func + Environment.NewLine);
                        }
                    }
                }

                // ---------------- ПОИСК КОРНЕЙ ----------------

                var intervals = FindIntervals(func, a, b, step);
                List<double> roots = new List<double>();

                if (intervals.Count == 0)
                {
                    for (double x = a; x <= b; x += 0.5)
                    {
                        try
                        {
                            double root = Iteration(func, x, lambda);

                            if (!roots.Any(r => Math.Abs(r - root) < 1e-2))
                                roots.Add(root);
                        }
                        catch { }
                    }
                }
                else
                {
                    foreach (var interval in intervals)
                    {
                        try
                        {
                            double x0 = (interval.Item1 + interval.Item2) / 2;

                            double root;

                            try
                            {
                                root = Iteration(func, x0, lambda);
                            }
                            catch
                            {
                                root = Secant(func, interval.Item1, interval.Item2);
                            }

                            if (!roots.Any(r => Math.Abs(r - root) < 1e-3))
                                roots.Add(root);
                        }
                        catch { }
                    }
                }

                if (roots.Count == 0)
                {
                    MessageBox.Show("Корни не найдены");
                    return;
                }

                // ---------------- ВЫВОД ----------------

                answerLabel.Text = "Корни:\n";
                foreach (var r in roots)
                    answerLabel.Text += r.ToString("F6") + "\n";

                DrawChart(func, a - 5, b + 5);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void DrawChart(string func, double minX, double maxX)
        {
            chart1.Series.Clear();

            var series = chart1.Series.Add("f(x)");
            series.ChartType = SeriesChartType.Line;

            for (double x = minX; x <= maxX; x += 0.1)
            {
                double y = Evaluate(func, x);

                if (!double.IsNaN(y) && !double.IsInfinity(y))
                    series.Points.AddXY(x, y);
            }
        }

        // -------------------- ЗАГРУЗКА ФУНКЦИЙ --------------------

        private void FormIteration_Load(object sender, EventArgs e)
        {
            string path = Application.StartupPath + "\\functions.txt";

            if (System.IO.File.Exists(path))
            {
                var lines = System.IO.File.ReadAllLines(path);

                foreach (var line in lines)
                {
                    if (!comboBox1.Items.Contains(line))
                        comboBox1.Items.Add(line);
                }
            }
        }


    }
}

        
    


