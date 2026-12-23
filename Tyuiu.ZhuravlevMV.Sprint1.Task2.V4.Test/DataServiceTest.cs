using Tyuiu.ZhuravlevMV.Sprint1.Task2.V4.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task2.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression() { Assert.AreEqual(25, new DataService().CalculateSquare(5)); }
    }
}
