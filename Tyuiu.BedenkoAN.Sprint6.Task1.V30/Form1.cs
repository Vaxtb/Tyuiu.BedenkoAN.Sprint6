using Tyuiu.BedenkoAN.Sprint6.Task1.V30.Lib;
namespace Tyuiu.BedenkoAN.Sprint6.Task1.V30
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();



        private void TextBoxOut_BAN_Click(object sender, EventArgs e)
        {
            try
            {
                int start = Convert.ToInt32(TextBoxIn1_BAN.Text);
                int stop = Convert.ToInt32(TextBoxIn2_BAN.Text);
                double[] res = ds.GetMassFunction(start, stop);
                TextBoxOut_BAN.Text = "+------+----------+" + Environment.NewLine;
                TextBoxOut_BAN.Text += "|   X  |   F(x)   |" + Environment.NewLine;
                TextBoxOut_BAN.Text += "+------+----------+" + Environment.NewLine;
                for (int i = 0; i < res.Length; i++)
                {
                    int x = start + i;
                    TextBoxOut_BAN.Text += string.Format("| {0,4} | {1,8:F2} |", x, res[i]) + Environment.NewLine;

                }
                TextBoxOut_BAN.Text += "+------+----------+";


            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ButtonStart_BAN_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void textBoxStart_BAN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }

        }
    }
}
