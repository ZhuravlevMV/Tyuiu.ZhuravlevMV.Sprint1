using Tyuiu.ZhuravlevMV.Sprint1.Task3.V8.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task3.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression() { Assert.AreEqual(41.096, new DataService().IncomeAmount(2500, 20, 30)); }
    }
}
