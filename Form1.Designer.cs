namespace Practice
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.nameLabel = new System.Windows.Forms.Label();
            this.infoButton = new System.Windows.Forms.Button();
            this.methodsBox = new System.Windows.Forms.GroupBox();
            this.buttonMethod3 = new System.Windows.Forms.Button();
            this.buttonMethod2 = new System.Windows.Forms.Button();
            this.buttonMethod4 = new System.Windows.Forms.Button();
            this.buttonMethod1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.textBoxXMin = new System.Windows.Forms.TextBox();
            this.textBoxXmax = new System.Windows.Forms.TextBox();
            this.textBoxStep = new System.Windows.Forms.TextBox();
            this.buttonCalc = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.buttondark = new System.Windows.Forms.Button();
            this.buttonLight = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.label3 = new System.Windows.Forms.Label();
            this.exitButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.methodsBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // nameLabel
            // 
            this.nameLabel.Font = new System.Drawing.Font("Tw Cen MT", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameLabel.Location = new System.Drawing.Point(3, 0);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(604, 52);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Отделение корней(root separation)";
            this.nameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.nameLabel.Click += new System.EventHandler(this.nameLabel_Click);
            // 
            // infoButton
            // 
            this.infoButton.Location = new System.Drawing.Point(12, 613);
            this.infoButton.Margin = new System.Windows.Forms.Padding(10);
            this.infoButton.Name = "infoButton";
            this.infoButton.Size = new System.Drawing.Size(149, 38);
            this.infoButton.TabIndex = 2;
            this.infoButton.Text = "О программе";
            this.infoButton.UseVisualStyleBackColor = true;
            this.infoButton.Click += new System.EventHandler(this.infoButton_Click);
            // 
            // methodsBox
            // 
            this.methodsBox.Controls.Add(this.buttonMethod3);
            this.methodsBox.Controls.Add(this.buttonMethod2);
            this.methodsBox.Controls.Add(this.buttonMethod4);
            this.methodsBox.Controls.Add(this.buttonMethod1);
            this.methodsBox.Location = new System.Drawing.Point(3, 165);
            this.methodsBox.Name = "methodsBox";
            this.methodsBox.Size = new System.Drawing.Size(310, 407);
            this.methodsBox.TabIndex = 4;
            this.methodsBox.TabStop = false;
            this.toolTip2.SetToolTip(this.methodsBox, "Выберите метод отделения корней\r\n");
            // 
            // buttonMethod3
            // 
            this.buttonMethod3.Location = new System.Drawing.Point(0, 249);
            this.buttonMethod3.Name = "buttonMethod3";
            this.buttonMethod3.Size = new System.Drawing.Size(306, 50);
            this.buttonMethod3.TabIndex = 2;
            this.buttonMethod3.Text = "Метод Ньютона";
            this.buttonMethod3.UseVisualStyleBackColor = true;
            this.buttonMethod3.Click += new System.EventHandler(this.buttonMethod3_Click);
            // 
            // buttonMethod2
            // 
            this.buttonMethod2.Location = new System.Drawing.Point(0, 153);
            this.buttonMethod2.Name = "buttonMethod2";
            this.buttonMethod2.Size = new System.Drawing.Size(306, 50);
            this.buttonMethod2.TabIndex = 1;
            this.buttonMethod2.Text = "Метод хорд";
            this.buttonMethod2.UseVisualStyleBackColor = true;
            this.buttonMethod2.Click += new System.EventHandler(this.buttonMethod2_Click);
            // 
            // buttonMethod4
            // 
            this.buttonMethod4.Location = new System.Drawing.Point(0, 349);
            this.buttonMethod4.Name = "buttonMethod4";
            this.buttonMethod4.Size = new System.Drawing.Size(306, 50);
            this.buttonMethod4.TabIndex = 3;
            this.buttonMethod4.Text = "Метод итерации";
            this.buttonMethod4.UseVisualStyleBackColor = true;
            this.buttonMethod4.Click += new System.EventHandler(this.buttonMethod4_Click);
            // 
            // buttonMethod1
            // 
            this.buttonMethod1.Location = new System.Drawing.Point(0, 43);
            this.buttonMethod1.Name = "buttonMethod1";
            this.buttonMethod1.Size = new System.Drawing.Size(306, 50);
            this.buttonMethod1.TabIndex = 0;
            this.buttonMethod1.Text = "Метод половинного деления";
            this.buttonMethod1.UseVisualStyleBackColor = true;
            this.buttonMethod1.Click += new System.EventHandler(this.buttonMethod1_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tw Cen MT", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 37);
            this.label1.TabIndex = 5;
            this.label1.Text = "Функция";
            // 
            // chart2
            // 
            chartArea1.Name = "ChartArea1";
            this.chart2.ChartAreas.Add(chartArea1);
            legend1.BackColor = System.Drawing.Color.Transparent;
            legend1.Name = "Legend1";
            this.chart2.Legends.Add(legend1);
            this.chart2.Location = new System.Drawing.Point(21, 122);
            this.chart2.Name = "chart2";
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "sin(x)";
            series2.BorderWidth = 2;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.Legend = "Legend1";
            series2.Name = "cos(x)";
            this.chart2.Series.Add(series1);
            this.chart2.Series.Add(series2);
            this.chart2.Size = new System.Drawing.Size(398, 350);
            this.chart2.TabIndex = 8;
            this.chart2.Text = "chart2";
            this.chart2.Click += new System.EventHandler(this.chart2_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(21, 92);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(345, 24);
            this.comboBox1.TabIndex = 9;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // textBoxXMin
            // 
            this.textBoxXMin.Location = new System.Drawing.Point(425, 122);
            this.textBoxXMin.Name = "textBoxXMin";
            this.textBoxXMin.Size = new System.Drawing.Size(58, 22);
            this.textBoxXMin.TabIndex = 11;
            // 
            // textBoxXmax
            // 
            this.textBoxXmax.Location = new System.Drawing.Point(425, 165);
            this.textBoxXmax.Name = "textBoxXmax";
            this.textBoxXmax.Size = new System.Drawing.Size(58, 22);
            this.textBoxXmax.TabIndex = 12;
            this.textBoxXmax.TextChanged += new System.EventHandler(this.textBoxXmax_TextChanged);
            // 
            // textBoxStep
            // 
            this.textBoxStep.Location = new System.Drawing.Point(425, 209);
            this.textBoxStep.Name = "textBoxStep";
            this.textBoxStep.Size = new System.Drawing.Size(58, 22);
            this.textBoxStep.TabIndex = 13;
            this.textBoxStep.TextChanged += new System.EventHandler(this.textBoxStep_TextChanged);
            // 
            // buttonCalc
            // 
            this.buttonCalc.Location = new System.Drawing.Point(425, 449);
            this.buttonCalc.Name = "buttonCalc";
            this.buttonCalc.Size = new System.Drawing.Size(75, 23);
            this.buttonCalc.TabIndex = 14;
            this.buttonCalc.Text = " Расчет";
            this.buttonCalc.UseVisualStyleBackColor = true;
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Tw Cen MT", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(85, 484);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 27);
            this.label2.TabIndex = 15;
            this.label2.Text = "Тема:";
            // 
            // buttondark
            // 
            this.buttondark.Location = new System.Drawing.Point(34, 523);
            this.buttondark.Name = "buttondark";
            this.buttondark.Size = new System.Drawing.Size(75, 26);
            this.buttondark.TabIndex = 16;
            this.buttondark.Text = "Черная";
            this.buttondark.UseVisualStyleBackColor = true;
            this.buttondark.Click += new System.EventHandler(this.buttondark_Click);
            // 
            // buttonLight
            // 
            this.buttonLight.Location = new System.Drawing.Point(145, 523);
            this.buttonLight.Name = "buttonLight";
            this.buttonLight.Size = new System.Drawing.Size(62, 26);
            this.buttonLight.TabIndex = 17;
            this.buttonLight.Text = "Белая";
            this.buttonLight.UseVisualStyleBackColor = true;
            this.buttonLight.Click += new System.EventHandler(this.buttonLight_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.infoButton);
            this.splitContainer1.Panel1.Controls.Add(this.nameLabel);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.comboBox1);
            this.splitContainer1.Panel1.Controls.Add(this.textBoxXMin);
            this.splitContainer1.Panel1.Controls.Add(this.textBoxXmax);
            this.splitContainer1.Panel1.Controls.Add(this.textBoxStep);
            this.splitContainer1.Panel1.Controls.Add(this.chart2);
            this.splitContainer1.Panel1.Controls.Add(this.buttonCalc);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.buttonLight);
            this.splitContainer1.Panel1.Controls.Add(this.buttondark);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.exitButton);
            this.splitContainer1.Panel2.Controls.Add(this.methodsBox);
            this.splitContainer1.Size = new System.Drawing.Size(959, 657);
            this.splitContainer1.SplitterDistance = 606;
            this.splitContainer1.TabIndex = 18;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Tw Cen MT", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(43, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(230, 38);
            this.label3.TabIndex = 6;
            this.label3.Text = "Методы";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(130, 613);
            this.exitButton.Margin = new System.Windows.Forms.Padding(10);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(143, 38);
            this.exitButton.TabIndex = 5;
            this.exitButton.Text = "Exit";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click_1);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.splitContainer1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(965, 663);
            this.tableLayoutPanel1.TabIndex = 18;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(965, 663);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.methodsBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Button infoButton;
        private System.Windows.Forms.GroupBox methodsBox;
        private System.Windows.Forms.Button buttonMethod1;
        private System.Windows.Forms.Button buttonMethod4;
        private System.Windows.Forms.Button buttonMethod3;
        private System.Windows.Forms.Button buttonMethod2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip toolTip2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBoxXMin;
        private System.Windows.Forms.TextBox textBoxXmax;
        private System.Windows.Forms.TextBox textBoxStep;
        private System.Windows.Forms.Button buttonCalc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttondark;
        private System.Windows.Forms.Button buttonLight;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}

