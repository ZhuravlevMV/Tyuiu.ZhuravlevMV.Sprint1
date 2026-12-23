using Tyuiu.ZhuravlevMV.Sprint1.Task4.V7.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task4.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression() { Assert.AreEqual(3, new DataService().Calculate(4, 1)); }
    }
}
