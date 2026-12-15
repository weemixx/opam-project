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
                Console.WriteLine("=== Доставка їжі ===");
                Console.WriteLine("1 - довідка про програму");
                Console.WriteLine("2 - таблиця вартості доставки");
                Console.WriteLine("3 - завантаження кур'єрів за днями");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowDeliveryCostTable();
                        Pause();
                        break;
                    case "3":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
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

        static void ShowDeliveryCostTable()
        {
            double from = 1.0;
            double to = 5.0;
            double step = 0.5;

            Console.WriteLine("Таблиця вартості доставки залежно від відстані:\n");
            Console.WriteLine($"{"Відстань (км)",15}{"Вартість (грн)",18}");
            Console.WriteLine(new string('-', 33));

            for (double distance = from; distance <= to + 1e-9; distance += step)
            {
                double price = 50.0 + distance * 14.5;
                Console.WriteLine($"{distance,15:F2}{price,18:F2}");
            }
        }
    }
}