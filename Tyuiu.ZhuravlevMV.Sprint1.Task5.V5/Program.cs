using System;
using Tyuiu.ZhuravlevMV.Sprint1.Task5.V5.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task5.V5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #1 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("Введите положительное вещественное число X:");
            double x = Convert.ToDouble(Console.ReadLine());
            int d = ds.Calculate(x);
            Console.WriteLine("Первая цифра дробной части: " + d);
            Console.ReadKey();
        }
    }
}
