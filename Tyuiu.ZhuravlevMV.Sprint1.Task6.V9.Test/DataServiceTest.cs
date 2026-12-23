using Tyuiu.ZhuravlevMV.Sprint1.Task6.V9.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task6.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidString() { Assert.AreEqual("ohell dlrow", new DataService().MoveLetterToStart("hello world")); }
    }
}
