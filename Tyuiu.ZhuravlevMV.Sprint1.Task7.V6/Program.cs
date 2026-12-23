using System;
using Tyuiu.ZhuravlevMV.Sprint1.Task7.V6.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task7.V6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #1 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("Введите X:");
            double x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите Y:");
            double y = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Результат: " + ds.Calculate(x, y));
            Console.ReadKey();
        }
    }
}
