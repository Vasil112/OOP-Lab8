using System;
using OOPLib;

namespace OOPConsole
{
    internal class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 – Рідини (Liquid / Alcohol / Petrol)");
                Console.WriteLine("2 – Дроби (Fraction)");
                Console.WriteLine("0 – Вихід");
                Console.Write("Ваш вибір: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        DemoLiquids();
                        break;
                    case "2":
                        DemoFractions();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Натисніть будь-яку клавішу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void DemoLiquids()
        {
            Console.Clear();
            Console.WriteLine("=== Демонстрація роботи з рідинами ===\n");

            Liquid water = new Liquid("Вода", 1000, 72);
            Alcohol ethanol = new Alcohol("Етанол", 789, 22, 96);
            Petrol a95 = new Petrol("A-95", 740, 20, 95);

            Alcohol ethanolCopy = new Alcohol(ethanol);
            Petrol a95Copy = new Petrol(a95);

            Liquid[] liquids = { water, ethanol, a95, ethanolCopy, a95Copy };

            Console.WriteLine("Початковий список рідин (поліморфний виклик ShowInfo):\n");
            foreach (var liq in liquids)
            {
                liq.ShowInfo();
                Console.WriteLine();
            }

            Console.WriteLine("Зміна властивостей деяких об'єктів...\n");
            ethanol.ChangeStrength(70);
            a95.ChangeOctaneNumber(98);
            water.ChangeSurfaceTension(68);

            foreach (var liq in liquids)
            {
                liq.ShowInfo();
                Console.WriteLine();
            }
            
            Console.WriteLine("Сортування рідин за густиною (IComparable<Liquid>):\n");
            Array.Sort(liquids);

            foreach (var liq in liquids)
            {
                Console.WriteLine($"{liq.GetType().Name,-10} | {liq.Name,-15} | густина = {liq.Density}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey();
        }

        static void DemoFractions()
        {
            Console.Clear();
            Console.WriteLine("=== Демонстрація роботи з дробами (Fraction) ===\n");

            Fraction fDefault = new Fraction();          
            Fraction fInt = new Fraction(5);            
            Fraction fFull = new Fraction(6, 8);        
            Fraction fCopy = new Fraction(fFull);       

            Console.WriteLine("Робота конструкторів:");
            Console.WriteLine($"  Конструктор за замовчуванням: fDefault = {fDefault}");
            Console.WriteLine($"  Конструктор з одним параметром: fInt = {fInt}");
            Console.WriteLine($"  Конструктор з двома параметрами: fFull = {fFull}");
            Console.WriteLine($"  Конструктор копіювання: fCopy = {fCopy}\n");

            Fraction a = new Fraction(1, 3);
            Fraction b = new Fraction(2, 5);

            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}\n");

            Console.WriteLine("Унарні оператори:");
            Console.WriteLine($"  +a = {+a}");
            Console.WriteLine($"  -a = {-a}\n");

            Console.WriteLine("Бінарні арифметичні оператори:");
            Fraction sum = a + b;
            Fraction diff = a - b;
            Fraction prod = a * b;
            Fraction quot = a / b;

            Console.WriteLine($"  a + b = {sum}");
            Console.WriteLine($"  a - b = {diff}");
            Console.WriteLine($"  a * b = {prod}");
            Console.WriteLine($"  a / b = {quot}\n");

            Console.WriteLine("Операції порівняння:");
            Console.WriteLine($"  a > b  : {a > b}");
            Console.WriteLine($"  a < b  : {a < b}");
            Console.WriteLine($"  a >= b : {a >= b}");
            Console.WriteLine($"  a <= b : {a <= b}");
            Console.WriteLine($"  a == b : {a == b}");
            Console.WriteLine($"  a != b : {a != b}\n");

            Console.WriteLine("Перетворення до double:");
            double aDouble = (double)a;
            double bDouble = (double)b;
            Console.WriteLine($"  (double)a = {aDouble}");
            Console.WriteLine($"  (double)b = {bDouble}\n");

            Fraction[] arr = { a, b, sum, diff, prod, quot, fFull, fInt };
            Array.Sort(arr);

            Console.WriteLine("Сортування масиву дробів (IComparable<Fraction>):");
            foreach (var f in arr)
            {
                Console.WriteLine($"  {f} ≈ {(double)f}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey();
        }
    }
}
