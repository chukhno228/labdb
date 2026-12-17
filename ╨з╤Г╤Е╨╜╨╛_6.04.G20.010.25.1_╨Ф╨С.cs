// Тема: Додаткове завдання (Додаткові бали).
// Лабораторна робота №3 з використанням функцій (методів)
// Виконала студентка Чухно К. Р.
// Факультет ІТ, курс 2, група 6.04.G20.010.25.1
// Варіант 11
//
// ОПИС ПРОГРАМИ:
// Обчислення функції F = f(a, b, c, x):
//   F = a*x^2 + b^2*x,      якщо c < 0 і b != 0   (гілка 1)
//   F = (x + a) / (x + c),  якщо c > 0 і b = 0    (гілка 2)
//   F = x / c,              в інших випадках      (гілка 3)
// Кожна дія винесена в окремий метод:
//   ReadNumber   - введення одного числа з клавіатури
//   ChooseBranch - вибір номера гілки за значеннями b і c
//   CalcF        - обчислення F для обраної гілки
//   PrintResult  - виведення результату на екран
// Вхід:  дійсні числа a, b, c, x (вводяться з клавіатури)
// Вихід: номер обраної гілки і значення F

using System;
using System.Text;

namespace Lab_DB_functions
{
    class Program
    {
        // Виводить на екран запрошення і повертає введене число
        static double ReadNumber(string name)
        {
            Console.Write(name + " = ");
            return Convert.ToDouble(Console.ReadLine());
        }

        // Повертає номер гілки (1, 2 або 3) за значеннями b і c
        static int ChooseBranch(double b, double c)
        {
            if (c < 0 && b != 0)
                return 1;
            else if (c > 0 && b == 0)
                return 2;
            else
                return 3;
        }

        // Обчислює F для гілки з номером n
        static double CalcF(int n, double a, double b, double c, double x)
        {
            double F;
            if (n == 1)
                F = a * x * x + b * b * x;
            else if (n == 2)
                F = (x + a) / (x + c);
            else
                F = x / c;
            return F;
        }

        // Виводить номер гілки і значення F; нічого не повертає (void)
        static void PrintResult(int n, double F)
        {
            Console.WriteLine("Обрана гілка № " + n);
            // при діленні на нуль double дає нескінченність або NaN
            if (double.IsInfinity(F) || double.IsNaN(F))
                Console.WriteLine("F не існує (ділення на нуль)");
            else
                Console.WriteLine("F = " + F);
        }

        static void Main(string[] args)
        {
            // щоб українські літери нормально виводились
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("Додаткове завдання: ЛР3 з функціями, варіант 11");
            Console.WriteLine("Виконала: Чухно К. Р., група 6.04.G20.010.25.1");
            Console.WriteLine("Дата і час запуску: " + DateTime.Now);
            Console.WriteLine();
            Console.WriteLine("Введіть чотири дійсні числа");
            Console.WriteLine("(дробову частину пишіть через кому)");

            // виклики методів: значення, які повертає метод, записуємо у змінні
            double a = ReadNumber("a");
            double b = ReadNumber("b");
            double c = ReadNumber("c");
            double x = ReadNumber("x");

            int n = ChooseBranch(b, c);
            double F = CalcF(n, a, b, c, x);

            Console.WriteLine();
            PrintResult(n, F);

            Console.WriteLine();
            Console.Write("Для завершення програми натисніть <Enter>");
            Console.ReadLine();
        }
    }
}
