using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Tyuiu.BedenkoAN.Sprint6.Task5.V21
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ChartArea chartArea1 = new ChartArea();
            Series series1 = new Series();
            Title title1 = new Title();
            groupBoxTask_BAN = new GroupBox();
            labelTask_BAN = new Label();
            buttonDone_BAN = new Button();
            buttonOpen_BAN = new Button();
            buttonHelp_BAN = new Button();
            groupBoxOut_BAN = new GroupBox();
            dataGridViewOut_BAN = new DataGridView();
            chartFunction_BAN = new Chart();
            groupBoxTask_BAN.SuspendLayout();
            groupBoxOut_BAN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BAN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_BAN).BeginInit();
            SuspendLayout();
            //
            // groupBoxTask_BAN
            //
            groupBoxTask_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask_BAN.Controls.Add(labelTask_BAN);
            groupBoxTask_BAN.Location = new Point(12, 6);
            groupBoxTask_BAN.Name = "groupBoxTask_BAN";
            groupBoxTask_BAN.Size = new Size(600, 100);
            groupBoxTask_BAN.TabIndex = 0;
            groupBoxTask_BAN.TabStop = false;
            groupBoxTask_BAN.Text = "Условие";
            //
            // labelTask_BAN
            //
            labelTask_BAN.Dock = DockStyle.Fill;
            labelTask_BAN.Name = "labelTask_BAN";
            labelTask_BAN.TabIndex = 0;
            labelTask_BAN.Text = "Прочитать данные из файла InPutFileTask5V21.txt. Вывести в dataGridView. Дан список из 20 чисел. Вывести все числа, кратные 3. Построить диаграмму по этим значениям. У вещественных значений округлить до трёх знаков после запятой.";
            //
            // buttonDone_BAN
            //
            buttonDone_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDone_BAN.BackColor = Color.ForestGreen;
            buttonDone_BAN.FlatStyle = FlatStyle.Flat;
            buttonDone_BAN.ForeColor = Color.White;
            buttonDone_BAN.Location = new Point(630, 30);
            buttonDone_BAN.Name = "buttonDone_BAN";
            buttonDone_BAN.Size = new Size(110, 45);
            buttonDone_BAN.TabIndex = 1;
            buttonDone_BAN.Text = "Выполнить";
            buttonDone_BAN.UseVisualStyleBackColor = false;
            buttonDone_BAN.Click += buttonDone_BAN_Click;
            //
            // buttonOpen_BAN
            //
            buttonOpen_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpen_BAN.BackColor = Color.RoyalBlue;
            buttonOpen_BAN.FlatStyle = FlatStyle.Flat;
            buttonOpen_BAN.ForeColor = Color.White;
            buttonOpen_BAN.Location = new Point(750, 30);
            buttonOpen_BAN.Name = "buttonOpen_BAN";
            buttonOpen_BAN.Size = new Size(110, 45);
            buttonOpen_BAN.TabIndex = 2;
            buttonOpen_BAN.Text = "Открыть файл";
            buttonOpen_BAN.UseVisualStyleBackColor = false;
            buttonOpen_BAN.Click += buttonOpen_BAN_Click;
            //
            // buttonHelp_BAN
            //
            buttonHelp_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_BAN.BackColor = Color.DodgerBlue;
            buttonHelp_BAN.FlatStyle = FlatStyle.Flat;
            buttonHelp_BAN.ForeColor = Color.White;
            buttonHelp_BAN.Location = new Point(870, 30);
            buttonHelp_BAN.Name = "buttonHelp_BAN";
            buttonHelp_BAN.Size = new Size(110, 45);
            buttonHelp_BAN.TabIndex = 3;
            buttonHelp_BAN.Text = "Справка";
            buttonHelp_BAN.UseVisualStyleBackColor = false;
            buttonHelp_BAN.Click += buttonHelp_BAN_Click;
            //
            // groupBoxOut_BAN
            //
            groupBoxOut_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxOut_BAN.Controls.Add(dataGridViewOut_BAN);
            groupBoxOut_BAN.Location = new Point(12, 115);
            groupBoxOut_BAN.Name = "groupBoxOut_BAN";
            groupBoxOut_BAN.Size = new Size(250, 473);
            groupBoxOut_BAN.TabIndex = 4;
            groupBoxOut_BAN.TabStop = false;
            groupBoxOut_BAN.Text = "Вывод данных:";
            //
            // dataGridViewOut_BAN
            //
            dataGridViewOut_BAN.AllowUserToAddRows = false;
            dataGridViewOut_BAN.AllowUserToDeleteRows = false;
            dataGridViewOut_BAN.AllowUserToResizeRows = false;
            dataGridViewOut_BAN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_BAN.BackgroundColor = SystemColors.Control;
            dataGridViewOut_BAN.Dock = DockStyle.Fill;
            dataGridViewOut_BAN.Name = "dataGridViewOut_BAN";
            dataGridViewOut_BAN.ReadOnly = true;
            dataGridViewOut_BAN.RowHeadersVisible = false;
            dataGridViewOut_BAN.TabIndex = 0;
            //
            // chartFunction_BAN
            //
            chartFunction_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.AxisX.Title = "Ось X";
            chartArea1.AxisY.Title = "Ось Y";
            chartArea1.Name = "ChartArea1";
            chartFunction_BAN.ChartAreas.Add(chartArea1);
            chartFunction_BAN.Location = new Point(270, 115);
            chartFunction_BAN.Name = "chartFunction_BAN";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = SeriesChartType.Column;
            series1.Color = Color.Green;
            series1.Name = "Series1";
            chartFunction_BAN.Series.Add(series1);
            chartFunction_BAN.Size = new Size(718, 473);
            chartFunction_BAN.TabIndex = 5;
            title1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            title1.Name = "Title1";
            title1.Text = "Диаграмма значений, кратных 3";
            chartFunction_BAN.Titles.Add(title1);
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(chartFunction_BAN);
            Controls.Add(groupBoxOut_BAN);
            Controls.Add(buttonHelp_BAN);
            Controls.Add(buttonOpen_BAN);
            Controls.Add(buttonDone_BAN);
            Controls.Add(groupBoxTask_BAN);
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск 5 | Вариант 21 | Беденко А. Н.";
            groupBoxTask_BAN.ResumeLayout(false);
            groupBoxOut_BAN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BAN).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_BAN).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_BAN;
        private Label labelTask_BAN;
        private Button buttonDone_BAN;
        private Button buttonOpen_BAN;
        private Button buttonHelp_BAN;
        private GroupBox groupBoxOut_BAN;
        private DataGridView dataGridViewOut_BAN;
        private Chart chartFunction_BAN;
    }
}
