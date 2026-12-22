using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BedenkoAN.Sprint6.Task6.V10.Lib
{
    public class DataService : ISprint6Task6V10
    {
        public string CollectTextFromFile(string path)
        {
            string result = "";

            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    
                    string[] words = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int i = 0; i < words.Length; i++)
                    {
                        if (words[i].Contains('w'))
                        {
                            if (result != "")
                            {
                                result += " ";
                            }
                            result += words[i];
                        }
                    }
                }
            }

            return result;
        }
    }
}
