using System;
using Tyuiu.ZhuravlevMV.Sprint1.Task3.V8.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint1.Task3.V8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #1 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1 | Задание #3 | Вариант #8 | Журавлев М. В. | ИБКСб-26-1       *");
            Console.WriteLine("***************************************************************************");
            Console.Write("Величина вклада (руб.) -> ");
            double s = Convert.ToDouble(Console.ReadLine());
            Console.Write("Срок вклада (дней) -> ");
            double d = Convert.ToDouble(Console.ReadLine());
            Console.Write("Процентная ставка (годовых) -> ");
            double p = Convert.ToDouble(Console.ReadLine());
            double income = ds.IncomeAmount(s, p, d);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine($"Доход: {income:F2} руб.");
            Console.WriteLine($"Сумма по окончании срока вклада: {(s + income):F2} руб.");
            Console.ReadKey();
        }
    }
}
