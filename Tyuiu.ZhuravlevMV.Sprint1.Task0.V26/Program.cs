using System;
using Tyuiu.ZhuravlevMV.Sprint1.Task0.V26.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task0.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #1 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1 | Задание #0 | Вариант #26 | Журавлев М. В. | ИБКСб-26-1      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.Calculate());
            Console.ReadKey();
        }
    }
}
