using System.Text;
using Tyuiu.BedenkoAN.Sprint6.Task7.V25.Lib;
namespace Tyuiu.BedenkoAN.Sprint6.Task7.V25
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string path = "";

        private void buttonOpen_BAN_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберете файл с матрицей";
            dialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    path = dialog.FileName;
                    string[] lines = File.ReadAllLines(path);
                    int rows = lines.Length;
                    int cols = lines[0].Split(';').Length;
                    dataGridViewIn_BAN.Rows.Clear();
                    dataGridViewIn_BAN.Columns.Clear();
                    for (int j = 0; j < cols; j++)
                    {
                        dataGridViewIn_BAN.Columns.Add("Col" + j, (j + 1).ToString());

                    }
                    for (int i = 0; i < rows; i++)
                    {
                        string[] values = lines[i].Split(';');
                        dataGridViewIn_BAN.Rows.Add(values);

                    }



                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка чтения файла: " + ex.Message);
                }

            }



        }

        private void buttonDone_BAN_Click(object sender, EventArgs e)
        {
            if (path == "")
            {
                MessageBox.Show("Сначала откройте файл с матрицей", "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                int[,] res = ds.GetMatrix(path);
                int rows = res.GetLength(0);
                int cols = res.GetLength(1);

                dataGridViewOut_BAN.Rows.Clear();
                dataGridViewOut_BAN.ColumnCount = cols;
                dataGridViewOut_BAN.RowCount = rows;

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        dataGridViewOut_BAN.Rows[i].Cells[j].Value = res[i, j];
                    }
                }
            }
            catch
            {
                MessageBox.Show("Не удалось обработать файл. Проверьте данные", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void buttonSave_BAN_Click(object sender, EventArgs e)
        {
            if (dataGridViewOut_BAN.Rows.Count == 0)
            {
                MessageBox.Show("Сначала нажмите «Выполнить»", "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Сохранить результат";
            dialog.FileName = "OutPutFileTask7.csv";
            dialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder text = new StringBuilder();
                    for (int i = 0; i < dataGridViewOut_BAN.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridViewOut_BAN.ColumnCount; j++)
                        {
                            text.Append(dataGridViewOut_BAN.Rows[i].Cells[j].Value);
                            if (j < dataGridViewOut_BAN.ColumnCount - 1)
                            {
                                text.Append(';');

                            }

                        }
                        text.Append(Environment.NewLine);
                    }
                    File.WriteAllText(dialog.FileName, text.ToString());
                    MessageBox.Show("Файл " + dialog.FileName + " сохранён успешно!", "Сообщение",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch
                {
                    MessageBox.Show("Сбой при сохранении файла", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        

        private void buttonHelp_BAN_Click(object sender, EventArgs e)
        {
            FormAbout about = new FormAbout();
            about.ShowDialog();

        }
    }
}
