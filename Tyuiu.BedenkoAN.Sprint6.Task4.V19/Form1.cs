using Tyuiu.BedenkoAN.Sprint6.Task4.V19.Lib;
namespace Tyuiu.BedenkoAN.Sprint6.Task4.V19
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();


        private void buttonDone_BAN_Click(object sender, EventArgs e)
        {
            try
            {
                int start = Convert.ToInt32(textBoxStart_BAN.Text);
                int stop = Convert.ToInt32(textBoxStop_BAN.Text);
                double[] array = ds.GetMassFunction(start, stop);
                chartFunction_BAN.ChartAreas[0].AxisX.Title = "Ось X";
                chartFunction_BAN.ChartAreas[0].AxisY.Title = "Ось Y";
                textBoxOut_BAN.Text = "";
                chartFunction_BAN.Series[0].Points.Clear();
                for (int i = 0; i < array.Length; i++)
                {
                    chartFunction_BAN.Series[0].Points.AddXY(start + i, array[i]);
                    textBoxOut_BAN.AppendText(array[i] + Environment.NewLine);

                }




            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка",
        MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void buttonSave_BAN_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "OutPutFileTask4V19.txt");
                File.WriteAllText(path, textBoxOut_BAN.Text);
                DialogResult dr = MessageBox.Show(
        "Файл " + path + " сохранён успешно!" + Environment.NewLine + "Открыть его в блокноте?",
        "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (dr == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }
    }
}
