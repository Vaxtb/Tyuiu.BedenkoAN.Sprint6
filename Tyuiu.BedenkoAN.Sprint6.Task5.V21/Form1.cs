using Tyuiu.BedenkoAN.Sprint6.Task5.V21.Lib;

namespace Tyuiu.BedenkoAN.Sprint6.Task5.V21
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = "";

        private void buttonOpen_BAN_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите файл с данными";
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                path = dialog.FileName;
                MessageBox.Show("Файл выбран:" + Environment.NewLine + path, "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonDone_BAN_Click(object sender, EventArgs e)
        {
            if (path == "")
            {
                MessageBox.Show("Сначала откройте файл с данными", "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                dataGridViewOut_BAN.Rows.Clear();
                dataGridViewOut_BAN.ColumnCount = 2;
                dataGridViewOut_BAN.Columns[0].HeaderText = "№";
                dataGridViewOut_BAN.Columns[1].HeaderText = "Значение";

                chartFunction_BAN.ChartAreas[0].AxisX.Title = "Ось X";
                chartFunction_BAN.ChartAreas[0].AxisY.Title = "Ось Y";
                chartFunction_BAN.Series[0].Points.Clear();

                double[] numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewOut_BAN.Rows.Add(i, numsMass[i]);
                    chartFunction_BAN.Series[0].Points.AddXY(i, numsMass[i]);
                }
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл. Проверьте данные", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_BAN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Выполнил студент группы ______ Беденко А. Н.",
                "Информация о разработчике", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
