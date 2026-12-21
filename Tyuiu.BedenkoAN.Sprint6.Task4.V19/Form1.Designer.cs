namespace Tyuiu.BedenkoAN.Sprint6.Task4.V19
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            groupBox1 = new GroupBox();
            label3 = new Label();
            buttonSave_BAN = new Button();
            buttonDone_BAN = new Button();
            label2 = new Label();
            label1 = new Label();
            textBoxStop_BAN = new TextBox();
            textBoxStart_BAN = new TextBox();
            groupBox2 = new GroupBox();
            textBoxOut_BAN = new TextBox();
            chartFunction_BAN = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_BAN).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(buttonSave_BAN);
            groupBox1.Controls.Add(buttonDone_BAN);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBoxStop_BAN);
            groupBox1.Controls.Add(textBoxStart_BAN);
            groupBox1.Location = new Point(2, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(822, 112);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label3
            // 
            label3.Location = new Point(12, 22);
            label3.Name = "label3";
            label3.Size = new Size(310, 87);
            label3.TabIndex = 6;
            label3.Text = resources.GetString("label3.Text");
            // 
            // buttonSave_BAN
            // 
            buttonSave_BAN.BackColor = SystemColors.Highlight;
            buttonSave_BAN.Location = new Point(643, 22);
            buttonSave_BAN.Name = "buttonSave_BAN";
            buttonSave_BAN.Size = new Size(75, 68);
            buttonSave_BAN.TabIndex = 5;
            buttonSave_BAN.Text = "Сохранить";
            buttonSave_BAN.UseVisualStyleBackColor = false;
            buttonSave_BAN.Click += buttonSave_BAN_Click;
            // 
            // buttonDone_BAN
            // 
            buttonDone_BAN.BackColor = Color.FromArgb(0, 192, 0);
            buttonDone_BAN.Location = new Point(540, 22);
            buttonDone_BAN.Name = "buttonDone_BAN";
            buttonDone_BAN.Size = new Size(75, 68);
            buttonDone_BAN.TabIndex = 4;
            buttonDone_BAN.Text = "Выполнить";
            buttonDone_BAN.UseVisualStyleBackColor = false;
            buttonDone_BAN.Click += buttonDone_BAN_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(461, 19);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 3;
            label2.Text = "конец";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(357, 21);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 2;
            label1.Text = "старт";
            // 
            // textBoxStop_BAN
            // 
            textBoxStop_BAN.Location = new Point(434, 40);
            textBoxStop_BAN.Name = "textBoxStop_BAN";
            textBoxStop_BAN.Size = new Size(100, 23);
            textBoxStop_BAN.TabIndex = 1;
            // 
            // textBoxStart_BAN
            // 
            textBoxStart_BAN.Location = new Point(328, 40);
            textBoxStart_BAN.Name = "textBoxStart_BAN";
            textBoxStart_BAN.Size = new Size(100, 23);
            textBoxStart_BAN.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxOut_BAN);
            groupBox2.Location = new Point(2, 118);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 342);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод";
            // 
            // textBoxOut_BAN
            // 
            textBoxOut_BAN.Location = new Point(12, 22);
            textBoxOut_BAN.Multiline = true;
            textBoxOut_BAN.Name = "textBoxOut_BAN";
            textBoxOut_BAN.ReadOnly = true;
            textBoxOut_BAN.ScrollBars = ScrollBars.Horizontal;
            textBoxOut_BAN.Size = new Size(182, 280);
            textBoxOut_BAN.TabIndex = 0;
            // 
            // chartFunction_BAN
            // 
            chartFunction_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            chartFunction_BAN.ChartAreas.Add(chartArea1);
            chartFunction_BAN.Location = new Point(208, 118);
            chartFunction_BAN.Name = "chartFunction_BAN";
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Name = "Series1";
            chartFunction_BAN.Series.Add(series1);
            chartFunction_BAN.Size = new Size(616, 331);
            chartFunction_BAN.TabIndex = 2;
            chartFunction_BAN.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "График функции F(x)";
            chartFunction_BAN.Titles.Add(title1);
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 461);
            Controls.Add(chartFunction_BAN);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_BAN).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button buttonSave_BAN;
        private Button buttonDone_BAN;
        private Label label2;
        private Label label1;
        private TextBox textBoxStop_BAN;
        private TextBox textBoxStart_BAN;
        private Label label3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_BAN;
        private TextBox textBoxOut_BAN;
    }
}
