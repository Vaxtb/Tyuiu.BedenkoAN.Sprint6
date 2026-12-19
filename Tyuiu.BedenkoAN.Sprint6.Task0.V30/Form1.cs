using Tyuiu.BedenkoAN.Sprint6.Task0.V30.Lib;
namespace Tyuiu.BedenkoAN.Sprint6.Task0.V30
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonDone_BAN_Click(object sender, EventArgs e)
        {
            try
            {
                int x = Convert.ToInt32(TextBoxIn_BAN.Text);
                double res = ds.Calculate(x);
                TextBoxOut_BAN.Text = res.ToString();
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
            
        }

        private void TextBoxIn_BAN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }   
        }
    }
}
