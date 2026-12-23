using System;
using Tyuiu.ZhuravlevMV.Sprint1.Task6.V9.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task6.V9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #1 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("Введите текст:");
            string str = Console.ReadLine();
            Console.WriteLine("Результат: " + ds.MoveLetterToStart(str));
            Console.ReadKey();
        }
    }
}
