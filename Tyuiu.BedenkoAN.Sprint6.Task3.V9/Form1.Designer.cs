namespace Tyuiu.BedenkoAN.Sprint6.Task3.V9
{
    partial class Form1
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
            groupBox1 = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            TextBoxOut_BAN = new TextBox();
            label1 = new Label();
            dataGridViewOut_BAN = new DataGridView();
            buttonDone_BAN = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BAN).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(352, 227);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Дано";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 85);
            label3.Name = "label3";
            label3.Size = new Size(328, 15);
            label3.TabIndex = 1;
            label3.Text = " Выполнить сортировку по возрастанию в пятом столбце.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 67);
            label2.Name = "label2";
            label2.Size = new Size(170, 15);
            label2.TabIndex = 0;
            label2.Text = "Дан массив 5 на 5 элементов.";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(479, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(286, 366);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод";
            // 
            // TextBoxOut_BAN
            // 
            TextBoxOut_BAN.Location = new Point(374, 415);
            TextBoxOut_BAN.Name = "TextBoxOut_BAN";
            TextBoxOut_BAN.ReadOnly = true;
            TextBoxOut_BAN.Size = new Size(100, 23);
            TextBoxOut_BAN.TabIndex = 1;
            TextBoxOut_BAN.TextChanged += TextBoxOut_BAN_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 28);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 0;
            label1.Text = "Результат";
            // 
            // dataGridViewOut_BAN
            // 
            dataGridViewOut_BAN.AllowUserToAddRows = false;
            dataGridViewOut_BAN.AllowUserToDeleteRows = false;
            dataGridViewOut_BAN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_BAN.BackgroundColor = SystemColors.Control;
            dataGridViewOut_BAN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_BAN.ColumnHeadersVisible = false;
            dataGridViewOut_BAN.Location = new Point(479, 79);
            dataGridViewOut_BAN.Name = "dataGridViewOut_BAN";
            dataGridViewOut_BAN.ReadOnly = true;
            dataGridViewOut_BAN.RowHeadersVisible = false;
            dataGridViewOut_BAN.ScrollBars = ScrollBars.None;
            dataGridViewOut_BAN.Size = new Size(268, 253);
            dataGridViewOut_BAN.TabIndex = 2;
            // 
            // buttonDone_BAN
            // 
            buttonDone_BAN.Location = new Point(364, 286);
            buttonDone_BAN.Name = "buttonDone_BAN";
            buttonDone_BAN.Size = new Size(75, 23);
            buttonDone_BAN.TabIndex = 3;
            buttonDone_BAN.Text = "Выполнить";
            buttonDone_BAN.UseVisualStyleBackColor = true;
            buttonDone_BAN.Click += buttonDone_BAN_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewOut_BAN);
            Controls.Add(TextBoxOut_BAN);
            Controls.Add(buttonDone_BAN);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BAN).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label1;
        private TextBox TextBoxOut_BAN;
        private DataGridView dataGridViewOut_BAN;
        private Label label3;
        private Label label2;
        private Button buttonDone_BAN;
    }
}
