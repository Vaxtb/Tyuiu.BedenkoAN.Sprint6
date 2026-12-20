using System.Data;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BedenkoAN.Sprint6.Task3.V9.Lib
{
    public class DataService : ISprint6Task3V9
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - 1; j++)
                {
                    if (matrix[j, 4] > matrix[j + 1, 4])
                    {
                        int temp = matrix[j, 4];
                        matrix[j, 4] = matrix[j + 1, 4];
                        matrix[j + 1, 4] = temp;
                    }
                }
            }
            return matrix;
        }
    }
}
