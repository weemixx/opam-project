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

            const int Capacity = 100;
            double[] orderSums = new double[Capacity];
            int count = 0;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        double from = ReadDouble("Введіть початкову відстань (км, 0,5 - 50): ", 0.5, 50.0);
                        double to = ReadDouble($"Введіть кінцеву відстань (км, {from:F2} - 100): ", from, 100.0);
                        double step = ReadDouble("Введіть крок зміни відстані (км, 0,1 - 20): ", 0.1, 20.0);
                        PrintDeliveryCostTable(from, to, step);
                        Pause();
                        break;
                    case "3":
                        int rows = ReadInt("Введіть кількість кур'єрів (1-20): ", 1, 20);
                        int cols = ReadInt("Введіть кількість днів (1-14): ", 1, 14);
                        PrintCourierWorkloadTable(rows, cols);
                        Pause();
                        break;
                    case "4":
                        double newSum = ReadDouble("Введіть суму замовлення (грн, 1 - 50000): ", 1.0, 50000.0);
                        AddOrderSum(orderSums, ref count, newSum, Capacity);
                        Console.WriteLine($"Поточна кількість записів у Main: {count}");
                        Pause();
                        break;
                    case "5":
                        PrintOrderSums(orderSums, count);
                        Pause();
                        break;
                    case "6":
                        int recordNumber = ReadInt("Введіть номер замовлення для видалення: ", -1000, 1000);
                        RemoveAt(orderSums, ref count, recordNumber - 1);
                        Pause();
                        break;
                    case "7":
                        PrintOrderStatistics(orderSums, count);
                        Pause();
                        break;
                    case "8":
                        DemonstrateValueAndReference();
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

        static void ShowMenu()
        {
            Console.WriteLine("=== Доставка їжі ===");
            Console.WriteLine("1 - довідка про програму");
            Console.WriteLine("2 - таблиця вартості доставки");
            Console.WriteLine("3 - завантаження кур'єрів за днями");
            Console.WriteLine("4 - додати суму замовлення");
            Console.WriteLine("5 - показати всі суми замовлень");
            Console.WriteLine("6 - видалити замовлення за номером");
            Console.WriteLine("7 - показати статистику замовлень");
            Console.WriteLine("8 - перевірка передавання значимих і посилальних типів");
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

        static void AddOrderSum(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: сховище заповнене, додати нове замовлення неможливо.");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine($"Замовлення №{count} на суму {newValue:F2} грн додано.");
        }

        static void PrintOrderSums(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список замовлень порожній.");
                return;
            }

            Console.WriteLine($"{"№",5}{"Сума замовлення (грн)",25}");
            Console.WriteLine(new string('-', 30));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,5}{values[i],25:F2}");
            }
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: неправильний номер запису.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            Console.WriteLine("Запис успішно видалено.");
        }

        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        static void FindMaxOrder(double[] values, int count, out double maxVal, out int maxNumber)
        {
            if (count <= 0)
            {
                maxVal = 0;
                maxNumber = 0;
                return;
            }

            maxVal = values[0];
            maxNumber = 1;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxVal)
                {
                    maxVal = values[i];
                    maxNumber = i + 1;
                }
            }
        }

        static void PrintOrderStatistics(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список замовлень порожній. Немає даних для статистики.");
                return;
            }

            CalculateStatistics(values, count, out double sum, out double average);
            FindMaxOrder(values, count, out double maxSum, out int maxNumber);

            Console.WriteLine("=== Статистика замовлень ===");
            Console.WriteLine($"Кількість замовлень: {count}");
            Console.WriteLine($"Загальна сума: {sum:F2} грн");
            Console.WriteLine($"Середній чек: {average:F2} грн");
            Console.WriteLine($"Найбільше замовлення: №{maxNumber} на суму {maxSum:F2} грн");
        }

        static void TryModifyInt(int number)
        {
            number = number + 100;
        }

        static void ModifyArrayElement(double[] values)
        {
            values[0] = values[0] + 100.0;
        }

        static void DemonstrateValueAndReference()
        {
            int ordersCount = 5;
            double[] sampleSums = { 150.0, 280.0, 420.0 };

            Console.WriteLine($"До виклику TryModifyInt: ordersCount = {ordersCount}");
            TryModifyInt(ordersCount);
            Console.WriteLine($"Після виклику TryModifyInt: ordersCount = {ordersCount}\n");

            Console.WriteLine($"До виклику ModifyArrayElement: sampleSums[0] = {sampleSums[0]:F2}");
            ModifyArrayElement(sampleSums);
            Console.WriteLine($"Після виклику ModifyArrayElement: sampleSums[0] = {sampleSums[0]:F2}");
        }
    }
}