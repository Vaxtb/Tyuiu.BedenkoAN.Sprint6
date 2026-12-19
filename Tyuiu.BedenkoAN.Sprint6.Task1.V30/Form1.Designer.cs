namespace Tyuiu.BedenkoAN.Sprint6.Task1.V30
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
            label1 = new Label();
            groupBox2 = new GroupBox();
            TextBoxOut_BAN = new TextBox();
            TextBoxIn1_BAN = new TextBox();
            TextBoxIn2_BAN = new TextBox();
            groupBox3 = new GroupBox();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxStart_BAN = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 24);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(343, 208);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(243, 15);
            label1.TabIndex = 1;
            label1.Text = "Протабулировать функцию из варианта 30";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(TextBoxOut_BAN);
            groupBox2.Location = new Point(565, 7);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 311);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // TextBoxOut_BAN
            // 
            TextBoxOut_BAN.Location = new Point(20, 36);
            TextBoxOut_BAN.Multiline = true;
            TextBoxOut_BAN.Name = "TextBoxOut_BAN";
            TextBoxOut_BAN.ReadOnly = true;
            TextBoxOut_BAN.ScrollBars = ScrollBars.Vertical;
            TextBoxOut_BAN.Size = new Size(146, 269);
            TextBoxOut_BAN.TabIndex = 2;
            // 
            // TextBoxIn1_BAN
            // 
            TextBoxIn1_BAN.Location = new Point(16, 50);
            TextBoxIn1_BAN.Name = "TextBoxIn1_BAN";
            TextBoxIn1_BAN.Size = new Size(100, 23);
            TextBoxIn1_BAN.TabIndex = 2;
            TextBoxIn1_BAN.Text = "-5";
            // 
            // TextBoxIn2_BAN
            // 
            TextBoxIn2_BAN.Location = new Point(162, 50);
            TextBoxIn2_BAN.Name = "TextBoxIn2_BAN";
            TextBoxIn2_BAN.Size = new Size(100, 23);
            TextBoxIn2_BAN.TabIndex = 3;
            TextBoxIn2_BAN.Text = "5";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(TextBoxIn1_BAN);
            groupBox3.Controls.Add(TextBoxIn2_BAN);
            groupBox3.Location = new Point(12, 311);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(313, 100);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ввод данных";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(177, 32);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 6;
            label4.Text = "Конец шага";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 32);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 4;
            label2.Text = "Старт шага ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 5;
            label3.Text = "label3";
            // 
            // textBoxStart_BAN
            // 
            textBoxStart_BAN.Location = new Point(396, 369);
            textBoxStart_BAN.Name = "textBoxStart_BAN";
            textBoxStart_BAN.Size = new Size(75, 23);
            textBoxStart_BAN.TabIndex = 6;
            textBoxStart_BAN.Text = "Выполнить";
            textBoxStart_BAN.UseVisualStyleBackColor = true;
            textBoxStart_BAN.Click += TextBoxOut_BAN_Click;
            textBoxStart_BAN.KeyPress += textBoxStart_BAN_KeyPress;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxStart_BAN);
            Controls.Add(label3);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private TextBox TextBoxOut_BAN;
        private TextBox TextBoxIn1_BAN;
        private TextBox TextBoxIn2_BAN;
        private GroupBox groupBox3;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button textBoxStart_BAN;
    }
}
