using System;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task5.V5.Lib
{
    public class DataService
    {
        public int Calculate(double x)
        {
            return (int)((x - Math.Truncate(x)) * 10);
        }
    }
}
