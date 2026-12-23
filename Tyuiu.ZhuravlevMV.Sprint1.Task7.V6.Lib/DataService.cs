using System;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task7.V6.Lib
{
    public class DataService
    {
        public double Calculate(double x, double y)
        {
            return Math.Round(Math.Pow(1 + 1 / Math.Pow(x, 2), x) - 12 * Math.Pow(x, 2) * y, 3);
        }
    }
}
