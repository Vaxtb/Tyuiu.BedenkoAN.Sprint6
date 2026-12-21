using System.ComponentModel.DataAnnotations;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BedenkoAN.Sprint6.Task5.V21.Lib
{
    public class DataService : ISprint6Task5V21
    {
        public int len = 0;
        public double[] LoadFromDataFile(string path)
        {
            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while((line = sr.ReadLine()) != null)
                {
                    len++;
                }
            }
            double[] numsarray = new double[len];
            int index = 0;
            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    numsarray[index] = Convert.ToDouble(line);
                    index++;
                }
            }
            int c = 0;
            for (int i = 0; i < numsarray.Length; i++)
            {
                if (numsarray[i] % 3 == 0)
                {
                    c += 1;
                }
            }
            double[] res = new double[c];
            int k = 0;
            for (int i = 0; i < numsarray.Length; i++)
            {
                if (numsarray[i] % 3 ==0)
                {
                    res[k] = Math.Round(numsarray[i], 3);
                    k++;
                }
            }
            return res;

        }
    }
}
