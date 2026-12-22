using Tyuiu.BedenkoAN.Sprint6.Task6.V10.Lib;

namespace Tyuiu.BedenkoAN.Sprint6.Task6.V10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = "";

        // Открыть файл и показать его в поле ввода
        private void buttonOpen_BAN_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите файл с данными";
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    path = dialog.FileName;
                    groupBoxIn_BAN.Text = "Ввод: " + path;
                    textBoxIn_BAN.Text = File.ReadAllText(path);
                    textBoxOut_BAN.Text = "";
                }
                catch
                {
                    MessageBox.Show("Не удалось открыть файл", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Найти слова с буквой w и вывести результат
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
                textBoxOut_BAN.Text = ds.CollectTextFromFile(path);
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Окно «О программе»
        private void buttonHelp_BAN_Click(object sender, EventArgs e)
        {
            FormAbout about = new FormAbout();
            about.ShowDialog();
        }
    }
}
