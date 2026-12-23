using Tyuiu.ZhuravlevMV.Sprint1.Task0.V26.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task0.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression() { Assert.AreEqual(7, new DataService().Calculate()); }
    }
}
