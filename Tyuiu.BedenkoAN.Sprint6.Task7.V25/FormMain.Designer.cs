namespace Tyuiu.BedenkoAN.Sprint6.Task7.V25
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBox1 = new GroupBox();
            buttonHelp_BAN = new Button();
            buttonSave_BAN = new Button();
            buttonDone_BAN = new Button();
            buttonOpen_BAN = new Button();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            label1 = new Label();
            groupBoxIn_BAN = new GroupBox();
            dataGridViewIn_BAN = new DataGridView();
            groupBoxOut_BAN = new GroupBox();
            dataGridViewOut_BAN = new DataGridView();
            toolTip1 = new ToolTip(components);
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBoxIn_BAN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_BAN).BeginInit();
            groupBoxOut_BAN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BAN).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(buttonHelp_BAN);
            groupBox1.Controls.Add(buttonSave_BAN);
            groupBox1.Controls.Add(buttonDone_BAN);
            groupBox1.Controls.Add(buttonOpen_BAN);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Location = new Point(3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1056, 59);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // buttonHelp_BAN
            // 
            buttonHelp_BAN.BackColor = Color.White;
            buttonHelp_BAN.Location = new Point(959, 10);
            buttonHelp_BAN.Name = "buttonHelp_BAN";
            buttonHelp_BAN.Size = new Size(75, 49);
            buttonHelp_BAN.TabIndex = 5;
            buttonHelp_BAN.Text = "?";
            toolTip1.SetToolTip(buttonHelp_BAN, "О программе");
            buttonHelp_BAN.UseVisualStyleBackColor = false;
            buttonHelp_BAN.Click += buttonHelp_BAN_Click;
            // 
            // buttonSave_BAN
            // 
            buttonSave_BAN.BackColor = Color.Cyan;
            buttonSave_BAN.Location = new Point(170, 13);
            buttonSave_BAN.Name = "buttonSave_BAN";
            buttonSave_BAN.Size = new Size(75, 40);
            buttonSave_BAN.TabIndex = 4;
            buttonSave_BAN.Text = "Сохранить";
            toolTip1.SetToolTip(buttonSave_BAN, "Сохранить результат в файл");
            buttonSave_BAN.UseVisualStyleBackColor = false;
            buttonSave_BAN.Click += buttonSave_BAN_Click;
            // 
            // buttonDone_BAN
            // 
            buttonDone_BAN.BackColor = Color.Lime;
            buttonDone_BAN.Location = new Point(87, 13);
            buttonDone_BAN.Name = "buttonDone_BAN";
            buttonDone_BAN.Size = new Size(77, 40);
            buttonDone_BAN.TabIndex = 3;
            buttonDone_BAN.Text = "Выполнить";
            toolTip1.SetToolTip(buttonDone_BAN, "Заменить кратные 5 в седьмом столбце на 2");
            buttonDone_BAN.UseVisualStyleBackColor = false;
            buttonDone_BAN.Click += buttonDone_BAN_Click;
            // 
            // buttonOpen_BAN
            // 
            buttonOpen_BAN.BackColor = Color.Yellow;
            buttonOpen_BAN.Location = new Point(6, 13);
            buttonOpen_BAN.Name = "buttonOpen_BAN";
            buttonOpen_BAN.Size = new Size(75, 40);
            buttonOpen_BAN.TabIndex = 2;
            buttonOpen_BAN.Text = "Открыть файл";
            toolTip1.SetToolTip(buttonOpen_BAN, "Открыть файл с матрицей");
            buttonOpen_BAN.UseVisualStyleBackColor = false;
            buttonOpen_BAN.Click += buttonOpen_BAN_Click;
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(0, 106);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 100);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(label1);
            groupBox3.Location = new Point(3, 67);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1056, 91);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Условие";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(1044, 65);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            label1.UseWaitCursor = true;
            // 
            // groupBoxIn_BAN
            // 
            groupBoxIn_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxIn_BAN.Controls.Add(dataGridViewIn_BAN);
            groupBoxIn_BAN.Location = new Point(3, 161);
            groupBoxIn_BAN.Name = "groupBoxIn_BAN";
            groupBoxIn_BAN.Size = new Size(464, 362);
            groupBoxIn_BAN.TabIndex = 2;
            groupBoxIn_BAN.TabStop = false;
            groupBoxIn_BAN.Text = "Ввод";
            // 
            // dataGridViewIn_BAN
            // 
            dataGridViewIn_BAN.AllowUserToAddRows = false;
            dataGridViewIn_BAN.AllowUserToDeleteRows = false;
            dataGridViewIn_BAN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_BAN.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewIn_BAN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_BAN.ColumnHeadersVisible = false;
            dataGridViewIn_BAN.Dock = DockStyle.Fill;
            dataGridViewIn_BAN.Location = new Point(3, 19);
            dataGridViewIn_BAN.Name = "dataGridViewIn_BAN";
            dataGridViewIn_BAN.ReadOnly = true;
            dataGridViewIn_BAN.RowHeadersVisible = false;
            dataGridViewIn_BAN.ScrollBars = ScrollBars.Vertical;
            dataGridViewIn_BAN.Size = new Size(458, 340);
            dataGridViewIn_BAN.TabIndex = 0;
            // 
            // groupBoxOut_BAN
            // 
            groupBoxOut_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBoxOut_BAN.Controls.Add(dataGridViewOut_BAN);
            groupBoxOut_BAN.Location = new Point(603, 161);
            groupBoxOut_BAN.Name = "groupBoxOut_BAN";
            groupBoxOut_BAN.Size = new Size(456, 362);
            groupBoxOut_BAN.TabIndex = 3;
            groupBoxOut_BAN.TabStop = false;
            groupBoxOut_BAN.Text = "Вывод";
            // 
            // dataGridViewOut_BAN
            // 
            dataGridViewOut_BAN.AllowUserToAddRows = false;
            dataGridViewOut_BAN.AllowUserToDeleteRows = false;
            dataGridViewOut_BAN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_BAN.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewOut_BAN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_BAN.ColumnHeadersVisible = false;
            dataGridViewOut_BAN.Dock = DockStyle.Fill;
            dataGridViewOut_BAN.Location = new Point(3, 19);
            dataGridViewOut_BAN.Name = "dataGridViewOut_BAN";
            dataGridViewOut_BAN.ReadOnly = true;
            dataGridViewOut_BAN.RowHeadersVisible = false;
            dataGridViewOut_BAN.ScrollBars = ScrollBars.Vertical;
            dataGridViewOut_BAN.Size = new Size(450, 340);
            dataGridViewOut_BAN.TabIndex = 0;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 535);
            Controls.Add(groupBoxOut_BAN);
            Controls.Add(groupBoxIn_BAN);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "FormMain";
            groupBox1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBoxIn_BAN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_BAN).EndInit();
            groupBoxOut_BAN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BAN).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBoxIn_BAN;
        private Button buttonHelp_BAN;
        private Button buttonSave_BAN;
        private Button buttonDone_BAN;
        private Button buttonOpen_BAN;
        private GroupBox groupBoxOut_BAN;
        private Label label1;
        private DataGridView dataGridViewIn_BAN;
        private DataGridView dataGridViewOut_BAN;
        private ToolTip toolTip1;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
