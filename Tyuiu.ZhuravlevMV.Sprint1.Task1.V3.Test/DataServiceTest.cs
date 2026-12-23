using Tyuiu.ZhuravlevMV.Sprint1.Task1.V3.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task1.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression() { Assert.AreEqual(2.75, new DataService().Calculate(1, 2)); }
    }
}
