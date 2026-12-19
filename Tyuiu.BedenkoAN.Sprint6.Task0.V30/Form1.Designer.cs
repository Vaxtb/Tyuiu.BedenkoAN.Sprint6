namespace Tyuiu.BedenkoAN.Sprint6.Task0.V30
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
            helpProvider1 = new HelpProvider();
            groupBoxTask_BAN = new GroupBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            groupBoxIn_BAN = new GroupBox();
            TextBoxIn_BAN = new TextBox();
            label2 = new Label();
            groupBoxOut_BAN = new GroupBox();
            TextBoxOut_BAN = new TextBox();
            label3 = new Label();
            buttonDone_BAN = new Button();
            groupBoxTask_BAN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxIn_BAN.SuspendLayout();
            groupBoxOut_BAN.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_BAN
            // 
            groupBoxTask_BAN.Controls.Add(pictureBox1);
            groupBoxTask_BAN.Controls.Add(label1);
            groupBoxTask_BAN.Location = new Point(28, 12);
            groupBoxTask_BAN.Name = "groupBoxTask_BAN";
            groupBoxTask_BAN.Size = new Size(760, 232);
            groupBoxTask_BAN.TabIndex = 0;
            groupBoxTask_BAN.TabStop = false;
            groupBoxTask_BAN.Text = "Условие";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Точечный_рисунок;
            pictureBox1.Location = new Point(232, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(105, 42);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 37);
            label1.Name = "label1";
            label1.Size = new Size(205, 15);
            label1.TabIndex = 0;
            label1.Text = "Вычислить выражение по формуле";
            // 
            // groupBoxIn_BAN
            // 
            groupBoxIn_BAN.Controls.Add(TextBoxIn_BAN);
            groupBoxIn_BAN.Controls.Add(label2);
            groupBoxIn_BAN.Location = new Point(28, 313);
            groupBoxIn_BAN.Name = "groupBoxIn_BAN";
            groupBoxIn_BAN.Size = new Size(200, 100);
            groupBoxIn_BAN.TabIndex = 1;
            groupBoxIn_BAN.TabStop = false;
            groupBoxIn_BAN.Text = "Ввод";
            // 
            // TextBoxIn_BAN
            // 
            TextBoxIn_BAN.Location = new Point(44, 39);
            TextBoxIn_BAN.Name = "TextBoxIn_BAN";
            TextBoxIn_BAN.Size = new Size(100, 23);
            TextBoxIn_BAN.TabIndex = 1;
            TextBoxIn_BAN.Text = "3";
            TextBoxIn_BAN.KeyPress += TextBoxIn_BAN_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 42);
            label2.Name = "label2";
            label2.Size = new Size(17, 15);
            label2.TabIndex = 0;
            label2.Text = "X:";
            // 
            // groupBoxOut_BAN
            // 
            groupBoxOut_BAN.Controls.Add(TextBoxOut_BAN);
            groupBoxOut_BAN.Controls.Add(label3);
            groupBoxOut_BAN.Location = new Point(563, 323);
            groupBoxOut_BAN.Name = "groupBoxOut_BAN";
            groupBoxOut_BAN.Size = new Size(200, 100);
            groupBoxOut_BAN.TabIndex = 2;
            groupBoxOut_BAN.TabStop = false;
            groupBoxOut_BAN.Text = "Вывод";
            // 
            // TextBoxOut_BAN
            // 
            TextBoxOut_BAN.Location = new Point(53, 46);
            TextBoxOut_BAN.Multiline = true;
            TextBoxOut_BAN.Name = "TextBoxOut_BAN";
            TextBoxOut_BAN.ReadOnly = true;
            TextBoxOut_BAN.Size = new Size(100, 23);
            TextBoxOut_BAN.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 19);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 0;
            label3.Text = "Result";
            // 
            // buttonDone_BAN
            // 
            buttonDone_BAN.FlatStyle = FlatStyle.Flat;
            buttonDone_BAN.Location = new Point(374, 355);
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
            Controls.Add(buttonDone_BAN);
            Controls.Add(groupBoxOut_BAN);
            Controls.Add(groupBoxIn_BAN);
            Controls.Add(groupBoxTask_BAN);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Беденко А. Н.";
            groupBoxTask_BAN.ResumeLayout(false);
            groupBoxTask_BAN.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxIn_BAN.ResumeLayout(false);
            groupBoxIn_BAN.PerformLayout();
            groupBoxOut_BAN.ResumeLayout(false);
            groupBoxOut_BAN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private HelpProvider helpProvider1;
        private GroupBox groupBoxTask_BAN;
        private GroupBox groupBoxIn_BAN;
        private GroupBox groupBoxOut_BAN;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private TextBox TextBoxIn_BAN;
        private TextBox TextBoxOut_BAN;
        private Label label3;
        private Button buttonDone_BAN;
    }
}
