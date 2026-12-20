using Tyuiu.BedenkoAN.Sprint6.Task3.V9.Lib;
namespace Tyuiu.BedenkoAN.Sprint6.Task3.V9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        int[,] matrix = {
            { -14, 25, 26, 18, 17 },
            {  28, 10,  6, -2,  4 },
            {  30, 25, -3, 11, -10 },
            {  11, 32, -5, -20, 25 },
            {   2, -18, 11, 8, -20 } };
        private void showmtrx(DataGridView grid, int[,] mtrx)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int cols = mtrx.GetLength(1);
            grid.Rows.Clear();
            grid.ColumnCount = cols;
            grid.RowCount = rows;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    grid.Rows[i].Cells[j].Value = mtrx[i, j];

                }
            }
        }
        private void buttonDone_BAN_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] res = ds.Calculate(matrix);
                showmtrx(dataGridViewOut_BAN, res);
            }
            catch
            {
                MessageBox.Show("Произошла ошибка", "Ошибка",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void TextBoxOut_BAN_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
