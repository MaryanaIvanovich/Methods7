using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Обязательная задача*. Два треугольника заданы длинами своих сторон. 
             * Определить, площадь какого из них больше (создать метод для вычисления  площади  треугольника по длинам его сторон).  
             * Для решения задачи можно использовать формулу Герона */
            Console.WriteLine("Введите параметры первого треугольника: ");
            double x1 = Convert.ToDouble(Console.ReadLine());
            double y1 = Convert.ToDouble(Console.ReadLine());
            double z1 = Convert.ToDouble(Console.ReadLine());
            double s1 = GetTriangleArea(x1, y1, z1);

            if (x1 + y1 <= z1 || x1 + z1 <= y1 || y1 + z1 <= x1)
            {
                Console.WriteLine("Треугольника с такими сторонами не существует.");
                return;
            }

            Console.WriteLine("Введите параметры второго треугольника: ");
            double x2 = Convert.ToDouble(Console.ReadLine());
            double y2 = Convert.ToDouble(Console.ReadLine());
            double z2 = Convert.ToDouble(Console.ReadLine());
            double s2 = GetTriangleArea(x2, y2, z2);

            if (x2 + y2 <= z2 || x2 + z2 <= y2 || y2 + z2 <= x2)
            {
                Console.WriteLine("Треугольника с такими сторонами не существует.");
                return;
            }

            if (s1 > s2)
            {
                Console.WriteLine("Площадь первого треугольника больше");
            }
            else if (s1 < s2)
            {
                Console.WriteLine("Площадь второго треугольника больше");
            }
            else if (s1 == s2)
            {
                Console.WriteLine("Треугольники равны");
            }
            Console.WriteLine("первый = {0:.00}\nвторой = {1:.00}", s1, s2);
            Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
            Console.ReadKey();

        }
        static double GetTriangleArea(double x, double y, double z)
        {

            double p = (x + y + z) / 2;
            return Math.Sqrt(p * (p - x) * (p - y) * (p - z));
        }
    }
}
