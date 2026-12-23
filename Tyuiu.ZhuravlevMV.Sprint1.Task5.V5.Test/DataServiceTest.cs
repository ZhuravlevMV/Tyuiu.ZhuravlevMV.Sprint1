using Tyuiu.ZhuravlevMV.Sprint1.Task5.V5.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task5.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression() { Assert.AreEqual(5, new DataService().Calculate(32.597)); }
    }
}
