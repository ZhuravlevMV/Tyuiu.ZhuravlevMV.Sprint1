using Tyuiu.ZhuravlevMV.Sprint1.Task7.V6.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task7.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression() { Assert.AreEqual(-10.0, new DataService().Calculate(1, 1)); }
    }
}
