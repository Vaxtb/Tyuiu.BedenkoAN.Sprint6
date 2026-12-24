using Tyuiu.BedenkoAN.Sprint6.Task7.V25.Lib;
namespace Tyuiu.BedenkoAN.Sprint6.Task7.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            
            string path = @"C:\DataSprint6_BAN\InPutDataFileTask7V25.csv";
            FileInfo fileinfo = new FileInfo(path);
            bool fileexists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileexists);

        }
    }
}
