using System;
using System.Text;

namespace dostavka
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowDeliveryCostTable(); Pause(); break;
                    case "3": ShowCourierWorkloadTable(); Pause(); break;
                    case "0": running = false; Console.WriteLine("До побачення."); break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Доставка їжі ===");
            Console.WriteLine("1 - довідка про програму");
            Console.WriteLine("2 - таблиця вартості доставки");
            Console.WriteLine("3 - завантаження кур'єрів за днями");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введіть дробове або ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min:F2} до {max:F2}.");
                    continue;
                }

                return value;
            }
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Доставка їжі");
            Console.WriteLine("Головна сутність: Замовлення (9 полів)");
            Console.WriteLine("Довідник: Статус\n");

            Console.WriteLine("Поля сутності «Замовлення»:");
            Console.WriteLine("1. номер (int)");
            Console.WriteLine("2. клієнт (string)");
            Console.WriteLine("3. адреса (string)");
            Console.WriteLine("4. склад замовлення (string)");
            Console.WriteLine("5. сума (double)");
            Console.WriteLine("6. кур'єр (string)");
            Console.WriteLine("7. час прийняття (string)");
            Console.WriteLine("8. час доставки (string)");
            Console.WriteLine("9. код статус (int, з довідника)");

            Console.WriteLine("\nПідсумкова величина: середній час доставки по кожному кур'єру.");
        }

        static double CalculateDeliveryCost(double distance)
        {
            return 50.0 + distance * 14.5;
        }

        static int CalculateCourierOrders(int courierIndex, int dayIndex)
        {
            return 4 + (courierIndex * 2 + dayIndex) % 7;
        }

        static void ShowDeliveryCostTable()
        {
            double from = ReadDouble("Введіть початкову відстань (км, 0,5 - 50): ", 0.5, 50.0);
            double to = ReadDouble($"Введіть кінцеву відстань (км, {from:F2} - 100): ", from, 100.0);
            double step = ReadDouble("Введіть крок зміни відстані (км, 0,1 - 20): ", 0.1, 20.0);

            PrintDeliveryCostTable(from, to, step);
        }

        static void PrintDeliveryCostTable(double from, double to, double step)
        {
            Console.WriteLine("\nТаблиця вартості доставки залежно від відстані:\n");
            Console.WriteLine($"{"Відстань (км)",15}{"Вартість (грн)",18}");
            Console.WriteLine(new string('-', 33));

            for (double distance = from; distance <= to + 1e-9; distance += step)
            {
                double price = CalculateDeliveryCost(distance);
                Console.WriteLine($"{distance,15:F2}{price,18:F2}");
            }
        }

        static void ShowCourierWorkloadTable()
        {
            int rows = ReadInt("Введіть кількість кур'єрів (1-20): ", 1, 20);
            int cols = ReadInt("Введіть кількість днів (1-14): ", 1, 14);

            PrintCourierWorkloadTable(rows, cols);
        }

        static void PrintCourierWorkloadTable(int rows, int cols)
        {
            Console.WriteLine("\nКількість доставлених замовлень:\n");

            Console.Write($"{"Кур'єр",-12}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{$"День {col}",9}");
            }
            Console.WriteLine($"{"Разом",10}");

            int lineWidth = 12 + cols * 9 + 10;
            Console.WriteLine(new string('-', lineWidth));

            for (int row = 1; row <= rows; row++)
            {
                int rowSum = 0;
                Console.Write($"{"Кур'єр " + row,-12}");

                for (int col = 1; col <= cols; col++)
                {
                    int orders = CalculateCourierOrders(row, col);
                    rowSum += orders;
                    Console.Write($"{orders,9}");
                }

                Console.WriteLine($"{rowSum,10}");
            }

            Console.WriteLine(new string('-', lineWidth));

            Console.Write($"{"Разом",-12}");
            int grandTotal = 0;

            for (int col = 1; col <= cols; col++)
            {
                int colSum = 0;
                for (int row = 1; row <= rows; row++)
                {
                    colSum += CalculateCourierOrders(row, col);
                }
                grandTotal += colSum;
                Console.Write($"{colSum,9}");
            }

            Console.WriteLine($"{grandTotal,10}");
        }
    }
}