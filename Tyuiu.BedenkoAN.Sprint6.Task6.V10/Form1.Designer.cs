namespace Tyuiu.BedenkoAN.Sprint6.Task6.V10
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelTop_BAN = new Panel();
            buttonOpen_BAN = new Button();
            buttonDone_BAN = new Button();
            buttonHelp_BAN = new Button();
            labelTask_BAN = new Label();
            tableLayoutPanel_BAN = new TableLayoutPanel();
            groupBoxIn_BAN = new GroupBox();
            textBoxIn_BAN = new TextBox();
            groupBoxOut_BAN = new GroupBox();
            textBoxOut_BAN = new TextBox();
            toolTip_BAN = new ToolTip(components);
            openFileDialog1 = new OpenFileDialog();
            panelTop_BAN.SuspendLayout();
            tableLayoutPanel_BAN.SuspendLayout();
            groupBoxIn_BAN.SuspendLayout();
            groupBoxOut_BAN.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop_BAN
            // 
            panelTop_BAN.Controls.Add(buttonOpen_BAN);
            panelTop_BAN.Controls.Add(buttonDone_BAN);
            panelTop_BAN.Controls.Add(buttonHelp_BAN);
            panelTop_BAN.Controls.Add(labelTask_BAN);
            panelTop_BAN.Dock = DockStyle.Top;
            panelTop_BAN.Location = new Point(0, 0);
            panelTop_BAN.Name = "panelTop_BAN";
            panelTop_BAN.Size = new Size(936, 150);
            panelTop_BAN.TabIndex = 0;
            // 
            // buttonOpen_BAN
            // 
            buttonOpen_BAN.BackColor = Color.RoyalBlue;
            buttonOpen_BAN.FlatStyle = FlatStyle.Flat;
            buttonOpen_BAN.ForeColor = Color.White;
            buttonOpen_BAN.Location = new Point(12, 10);
            buttonOpen_BAN.Name = "buttonOpen_BAN";
            buttonOpen_BAN.Size = new Size(110, 55);
            buttonOpen_BAN.TabIndex = 0;
            buttonOpen_BAN.Text = "Открыть файл";
            toolTip_BAN.SetToolTip(buttonOpen_BAN, "Открыть файл с данными");
            buttonOpen_BAN.UseVisualStyleBackColor = false;
            buttonOpen_BAN.Click += buttonOpen_BAN_Click;
            // 
            // buttonDone_BAN
            // 
            buttonDone_BAN.BackColor = Color.ForestGreen;
            buttonDone_BAN.FlatStyle = FlatStyle.Flat;
            buttonDone_BAN.ForeColor = Color.White;
            buttonDone_BAN.Location = new Point(130, 10);
            buttonDone_BAN.Name = "buttonDone_BAN";
            buttonDone_BAN.Size = new Size(110, 55);
            buttonDone_BAN.TabIndex = 1;
            buttonDone_BAN.Text = "Выполнить";
            toolTip_BAN.SetToolTip(buttonDone_BAN, "Найти слова с буквой w");
            buttonDone_BAN.UseVisualStyleBackColor = false;
            buttonDone_BAN.Click += buttonDone_BAN_Click;
            // 
            // buttonHelp_BAN
            // 
            buttonHelp_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_BAN.BackColor = Color.DodgerBlue;
            buttonHelp_BAN.FlatStyle = FlatStyle.Flat;
            buttonHelp_BAN.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            buttonHelp_BAN.ForeColor = Color.White;
            buttonHelp_BAN.Location = new Point(856, 10);
            buttonHelp_BAN.Name = "buttonHelp_BAN";
            buttonHelp_BAN.Size = new Size(70, 55);
            buttonHelp_BAN.TabIndex = 2;
            buttonHelp_BAN.Text = "?";
            toolTip_BAN.SetToolTip(buttonHelp_BAN, "О программе");
            buttonHelp_BAN.UseVisualStyleBackColor = false;
            buttonHelp_BAN.Click += buttonHelp_BAN_Click;
            // 
            // labelTask_BAN
            // 
            labelTask_BAN.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelTask_BAN.Location = new Point(12, 80);
            labelTask_BAN.Name = "labelTask_BAN";
            labelTask_BAN.Size = new Size(912, 60);
            labelTask_BAN.TabIndex = 3;
            labelTask_BAN.Text = resources.GetString("labelTask_BAN.Text");
            // 
            // tableLayoutPanel_BAN
            // 
            tableLayoutPanel_BAN.ColumnCount = 2;
            tableLayoutPanel_BAN.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel_BAN.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel_BAN.Controls.Add(groupBoxIn_BAN, 0, 0);
            tableLayoutPanel_BAN.Controls.Add(groupBoxOut_BAN, 1, 0);
            tableLayoutPanel_BAN.Dock = DockStyle.Fill;
            tableLayoutPanel_BAN.Location = new Point(0, 150);
            tableLayoutPanel_BAN.Name = "tableLayoutPanel_BAN";
            tableLayoutPanel_BAN.Padding = new Padding(8);
            tableLayoutPanel_BAN.RowCount = 1;
            tableLayoutPanel_BAN.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_BAN.Size = new Size(936, 394);
            tableLayoutPanel_BAN.TabIndex = 1;
            // 
            // groupBoxIn_BAN
            // 
            groupBoxIn_BAN.Controls.Add(textBoxIn_BAN);
            groupBoxIn_BAN.Dock = DockStyle.Fill;
            groupBoxIn_BAN.Location = new Point(11, 11);
            groupBoxIn_BAN.Name = "groupBoxIn_BAN";
            groupBoxIn_BAN.Size = new Size(454, 372);
            groupBoxIn_BAN.TabIndex = 0;
            groupBoxIn_BAN.TabStop = false;
            groupBoxIn_BAN.Text = "Ввод:";
            // 
            // textBoxIn_BAN
            // 
            textBoxIn_BAN.Dock = DockStyle.Fill;
            textBoxIn_BAN.Font = new Font("Consolas", 10F);
            textBoxIn_BAN.Location = new Point(3, 19);
            textBoxIn_BAN.Multiline = true;
            textBoxIn_BAN.Name = "textBoxIn_BAN";
            textBoxIn_BAN.ReadOnly = true;
            textBoxIn_BAN.ScrollBars = ScrollBars.Vertical;
            textBoxIn_BAN.Size = new Size(448, 350);
            textBoxIn_BAN.TabIndex = 0;
            // 
            // groupBoxOut_BAN
            // 
            groupBoxOut_BAN.Controls.Add(textBoxOut_BAN);
            groupBoxOut_BAN.Dock = DockStyle.Fill;
            groupBoxOut_BAN.Location = new Point(471, 11);
            groupBoxOut_BAN.Name = "groupBoxOut_BAN";
            groupBoxOut_BAN.Size = new Size(454, 372);
            groupBoxOut_BAN.TabIndex = 1;
            groupBoxOut_BAN.TabStop = false;
            groupBoxOut_BAN.Text = "Вывод:";
            // 
            // textBoxOut_BAN
            // 
            textBoxOut_BAN.Dock = DockStyle.Fill;
            textBoxOut_BAN.Font = new Font("Consolas", 10F);
            textBoxOut_BAN.Location = new Point(3, 19);
            textBoxOut_BAN.Multiline = true;
            textBoxOut_BAN.Name = "textBoxOut_BAN";
            textBoxOut_BAN.ReadOnly = true;
            textBoxOut_BAN.ScrollBars = ScrollBars.Vertical;
            textBoxOut_BAN.Size = new Size(448, 350);
            textBoxOut_BAN.TabIndex = 0;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(936, 544);
            Controls.Add(tableLayoutPanel_BAN);
            Controls.Add(panelTop_BAN);
            MinimumSize = new Size(700, 450);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск 6 | Вариант 10 | Беденко А. Н.";
            panelTop_BAN.ResumeLayout(false);
            tableLayoutPanel_BAN.ResumeLayout(false);
            groupBoxIn_BAN.ResumeLayout(false);
            groupBoxIn_BAN.PerformLayout();
            groupBoxOut_BAN.ResumeLayout(false);
            groupBoxOut_BAN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop_BAN;
        private Button buttonOpen_BAN;
        private Button buttonDone_BAN;
        private Button buttonHelp_BAN;
        private Label labelTask_BAN;
        private TableLayoutPanel tableLayoutPanel_BAN;
        private GroupBox groupBoxIn_BAN;
        private TextBox textBoxIn_BAN;
        private GroupBox groupBoxOut_BAN;
        private TextBox textBoxOut_BAN;
        private ToolTip toolTip_BAN;
        private OpenFileDialog openFileDialog1;
    }
}
