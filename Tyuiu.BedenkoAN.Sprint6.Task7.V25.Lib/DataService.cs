using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BedenkoAN.Sprint6.Task7.V25.Lib
{
    public class DataService : ISprint6Task7V25
    {
        public int[,] GetMatrix(string path)
        {
            int rows = 0;
            int columns = 0;

            
            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    rows++;
                    if (rows == 1)
                    {
                        columns = line.Split(';').Length;
                    }
                }
            }

            int[,] matrix = new int[rows, columns];

           
            int i = 0;
            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(';');
                    for (int j = 0; j < columns; j++)
                    {
                        matrix[i, j] = Convert.ToInt32(parts[j]);
                    }
                    i++;
                }
            }

            
            for (int k = 0; k < rows; k++)
            {
                if (matrix[k, 6] % 5 == 0)
                {
                    matrix[k, 6] = 2;
                }
            }
            return matrix;

        }
    }
}
