using Tyuiu.BedenkoAN.Sprint6.Task0.V30.Lib;
namespace Tyuiu.BedenkoAN.Sprint6.Task0.V30.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int x = 3;
            double res = ds.Calculate(x);
            double wait = 7.348;
            Assert.AreEqual(wait, res);
        }
    }
}
