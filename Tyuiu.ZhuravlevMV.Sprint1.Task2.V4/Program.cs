using System;
using Tyuiu.ZhuravlevMV.Sprint1.Task2.V4.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task2.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #1 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1 | Задание #2 | Вариант #4 | Журавлев М. В. | ИБКСб-26-1       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Введите длину стороны квадрата:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.CalculateSquare(a));
            Console.ReadKey();
        }
    }
}
