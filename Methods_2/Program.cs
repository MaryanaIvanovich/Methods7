using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Обязательная задача*. Создать метод для вычисления объема и площади поверхности куба по длине его ребра. */
            Console.WriteLine("Введите длину ребра куба: ");
            double a = Convert.ToDouble(Console.ReadLine());
            double s;
            double v;
            GetCube(a, out s, out v);
            Console.WriteLine("Площадь поверхности куба = {0}\nОбъём куба = {1}", s, v);
            Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
            Console.ReadKey();
        }
        static void GetCube(double a, out double s, out double v)
        {
            s = 6 * (Math.Pow(a, 2));
            v = (double)Math.Pow(a, 3);
        }
    }
}
