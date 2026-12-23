using System;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task3.V8.Lib
{
    public class DataService
    {
        public double IncomeAmount(double startAmount, double percent, double timeDays)
        {
            return Math.Round(startAmount * (percent / 100.0) * (timeDays / 365.0), 3);
        }
    }
}
