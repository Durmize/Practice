using DevExpress.Charts.Native;
using DevExpress.Data;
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

namespace Practice
{
    public partial class FormMethod1 : Form
    {
        private double EvaluateFunction(string expr, double x)
        {

            Expression e = new Expression(expr);
            e.Parameters["x"] = x;

            return
          Convert.ToDouble(e.Evaluate());
        }

        private double? Bisection(string func, double a, double b, int precision)
        {
            double fa = EvaluateFunction(func, a);
            double fb = EvaluateFunction(func, b);

            if (fa * fb > 0)
                return null;

            double eps = Math.Pow(10, -precision);

            int maxIter = 1000;
            int iter = 0;

            while (Math.Abs(b - a) > eps && iter < maxIter)
            {
                double mid = (a + b) / 2;
                double fmid = EvaluateFunction(func, mid);

                if (double.IsNaN(fmid) || double.IsInfinity(fmid))
                    return null;

                if (fa * fmid <= 0)
                {
                    b = mid;
                    fb = fmid;
                }
                else
                {
                    a = mid;
                    fa = fmid;
                }

                iter++;
            }

            return Math.Round((a + b) / 2, precision);
        }




        public FormMethod1()
        {
            InitializeComponent();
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private async void buttonCalc_Click(object sender, EventArgs e)
        {
            double Xmin = double.Parse(textBoxXMin.Text);
            double Xmax = double.Parse(textBoxXmax.Text);
            double Step = double.Parse(textBoxStep.Text);

            int precision = int.Parse(textBoxPrecision.Text);
            string func = comboBox1.Text;

            await Task.Run(() =>
            {
                Calculate(Xmin, Xmax, Step, precision, func);
            });

            string funct = comboBox1.Text;

            if (!comboBox1.Items.Contains(funct))
            {
                comboBox1.Items.Add(funct);

                if (Properties.Settings.Default.FunctionHistory == null)
                    Properties.Settings.Default.FunctionHistory = new System.Collections.Specialized.StringCollection();

                Properties.Settings.Default.FunctionHistory.Add(funct);
                Properties.Settings.Default.Save();
            }
            if(Properties.Settings.Default.FunctionHistory.Count > 10)
            {
                Properties.Settings.Default.FunctionHistory.RemoveAt(0);
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBoxXMin_TextChanged(object sender, EventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxStep_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormMethod1_Load(object sender, EventArgs e)
        {
            chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            if (Properties.Settings.Default.FunctionHistory != null)
            {
                comboBox1.Items.AddRange(Properties.Settings.Default.FunctionHistory.Cast<string>().ToArray());
            }

            chart1.Series.Clear();

            // линия графика
            chart1.Series.Add("Function");
            chart1.Series["Function"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

            // точки корней
            chart1.Series.Add("Roots");
            chart1.Series["Roots"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
            chart1.Series["Roots"].Color = System.Drawing.Color.Red;
            chart1.Series["Roots"].MarkerSize = 8;
        }
        private void Calculate(double Xmin, double Xmax, double Step, int precision, string func)
        {
            int count = (int)Math.Ceiling((Xmax - Xmin) / Step) + 1;

            double[] x = new double[count];
            double[] y = new double[count];

            for (int i = 0; i < count; i++)
            {
                x[i] = Xmin + Step * i;

                try
                {
                    y[i] = EvaluateFunction(func, x[i]);
                }
                catch
                {
                    y[i] = double.NaN;
                }
            }

            List<double> root = FindRoots(func, Xmin, Xmax, precision);

            this.Invoke(new Action(() =>
            {
                chart1.Series[0].Points.Clear();
                chart1.Series[0].Points.DataBindXY(x, y);

                if (root.Count > 0)
                {
                    answerLabel.Text = "Корни:\n";

                    foreach (var r in root)
                        answerLabel.Text += r + "\n";
                }
                else
                {
                    answerLabel.Text = "Нет пересечений с OX";
                }
                chart1.Series["Function"].Points.Clear();
                chart1.Series["Roots"].Points.Clear();

                chart1.Series["Function"].Points.DataBindXY(x, y);

                foreach (var r in root)
                {
                    chart1.Series["Roots"].Points.AddXY(r, 0);
                }
            }));
        }
            

        private List<double> FindRoots(string func, double Xmin, double Xmax, int precision)
        {
            List<double> roots = new List<double>();

            int steps = 200; // общее разбиение
            double dx = (Xmax - Xmin) / steps;

            double epsZero = 1e-4;

            for (int i = 0; i < steps; i++)
            {
                double a = Xmin + i * dx;
                double b = a + dx;

                double fa, fb;

                try
                {
                    fa = EvaluateFunction(func, a);
                    fb = EvaluateFunction(func, b);
                }
                catch
                {
                    continue;
                }

                
                if (Math.Abs(fa) < epsZero)
                {
                    AddRoot(roots, a, precision);
                    continue;
                }

               
                if (fa * fb < 0)
                {
                    double? root = Bisection(func, a, b, precision);

                    if (root != null)
                        AddRoot(roots, root.Value, precision);
                }
            }

            return roots;
        }
        private void AddRoot(List<double> roots, double value, int precision)
        {
            double r = Math.Round(value, precision);

            if (!roots.Any(x => Math.Abs(x - r) < Math.Pow(10, -precision)))
            {
                roots.Add(r);
            }
        }

        private void textBoxPrecision_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
