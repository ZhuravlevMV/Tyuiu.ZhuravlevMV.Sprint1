using tyuiu.cources.programming.interfaces.Sprint1;
using System;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task5.V5.Lib
{
    public class DataService : ISprint1Task5V5
    {
        public int Calculate(double x)
        {
            return (int)((x - Math.Truncate(x)) * 10);
        }
    }
}

