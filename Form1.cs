using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms;

namespace Practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void chart2_Click(object sender, EventArgs e)
        {

        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            double Xmin = double.Parse(textBoxXMin.Text);
            double Xmax = double.Parse(textBoxXmax.Text);
            double Step = double.Parse(textBoxStep.Text);

            int count = (int)Math.Ceiling((Xmax - Xmin) / Step) + 1;

            double[] x = new double[count];
            double[] y1 = new double[count];
            double[] y2 = new double[count];

            for (int i = 0; i < count; i++)
            {
                x[i] = Xmin + Step * i;
                y1[i] = Math.Sin(x[i]);
                y2[i] = Math.Cos(x[i]);
            }
            chart2.ChartAreas[0].AxisX.Minimum = Xmin;
            chart2.ChartAreas[0].AxisX.Maximum = Xmax;

            chart2.ChartAreas[0].AxisX.MajorGrid.Interval = Step;

            chart2.Series[0].Points.DataBindXY(x, y1);
            chart2.Series[1].Points.DataBindXY(x, y2);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void infoButton_Click(object sender, EventArgs e)
        {
            FormAbout about = new FormAbout();
            about.Show();
        }

        private void textBoxXmax_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonMethod1_Click(object sender, EventArgs e)
        {
            FormMethod1 form3 = new FormMethod1();
            form3.Show();
            
        }

        private void buttonMethod2_Click(object sender, EventArgs e)
        {
            FormMethod2 form4 = new FormMethod2();
            form4.Show();
            
        }

        private void buttonMethod3_Click(object sender, EventArgs e)
        {
            FormMethod3 form5 = new FormMethod3();
            form5.Show();
            
        }

        private void buttonMethod4_Click(object sender, EventArgs e)
        {
            FormMethod4 form6 = new FormMethod4();
            form6.Show();
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void nameLabel_Click(object sender, EventArgs e)
        {

        }

        private void textBoxStep_TextChanged(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void exitButton_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        void ApplyTheme(Color backColor, Color foreColor)
        {
            this.BackColor = backColor;
            this.ForeColor = foreColor;

            ApplyThemeToControls(this.Controls, backColor, foreColor);
        }

        void ApplyThemeToControls(Control.ControlCollection controls, Color backColor, Color foreColor)
        {
            foreach (Control ctrl in controls)
            {
                ctrl.BackColor = backColor;
                ctrl.ForeColor = foreColor;

                //Специальные случаи
                if (ctrl is TextBox)
                    ctrl.BackColor = Color.White;

                if (ctrl is Chart chart)
                {
                    chart.ChartAreas[0].BackColor = backColor;
                    chart.ChartAreas[0].AxisX.LabelStyle.ForeColor = foreColor;
                    chart.ChartAreas[0].AxisY.LabelStyle.ForeColor = foreColor;
                    chart.ChartAreas[0].AxisX.LineColor = foreColor;
                    chart.ChartAreas[0].AxisY.LineColor = foreColor;
                }

                if (ctrl.HasChildren)
                    ApplyThemeToControls(ctrl.Controls, backColor, foreColor);
            }
        }

        private void buttondark_Click(object sender, EventArgs e)
        {
            ApplyTheme(Color.FromArgb(30, 30, 30), Color.White);
        }

        private void buttonLight_Click(object sender, EventArgs e)
        {
            ApplyTheme(Color.White, Color.Black);
        }
    }
}
