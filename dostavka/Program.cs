using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace dostavka
{
    internal class Program
    {
        const string Separator = ";";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int UserCapacity = 50;
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] passwordHashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] clients = new string[Capacity];
            string[] addresses = new string[Capacity];
            string[] orderContents = new string[Capacity];
            double[] sums = new double[Capacity];
            string[] couriers = new string[Capacity];
            string[] acceptedTimes = new string[Capacity];
            string[] deliveryTimes = new string[Capacity];
            int[] statusIds = new int[Capacity];
            int count = 0;
            int nextId = 1;

            const int StatusCapacity = 20;
            int[] statusDictIds = new int[StatusCapacity];
            string[] statusDictNames = new string[StatusCapacity];
            bool[] statusDictActive = new bool[StatusCapacity];
            int statusDictCount = 0;
            int nextStatusDictId = 1;

            bool hasUnsavedChanges = false;

            Console.WriteLine($"Папка файлів даних: {AppContext.BaseDirectory}");
            Console.WriteLine($"Файл користувачів: {PathTo("users.txt")}");
            Console.WriteLine($"Файл довідника статусів: {PathTo("categories.txt")}");
            Console.WriteLine($"Файл замовлень: {PathTo("records.txt")}");

            LoadAllData(
                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity,
                statusDictIds, statusDictNames, statusDictActive, ref statusDictCount, ref nextStatusDictId, StatusCapacity,
                ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, ref count, ref nextId, Capacity);

            EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity);
            Console.WriteLine();

            int currentUserIndex = -1;
            bool running = true;

            while (running)
            {
                if (currentUserIndex < 0)
                {
                    ShowAuthMenu(hasUnsavedChanges);
                    string authChoice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    switch (authChoice)
                    {
                        case "1":
                            currentUserIndex = LoginUser(logins, passwordHashes, userActive, userCount);
                            if (currentUserIndex >= 0)
                            {
                                Console.WriteLine($"\nВітаємо, {fullNames[currentUserIndex]} ({roles[currentUserIndex]})!");
                            }
                            Pause();
                            break;
                        case "2":
                            if (RegisterUser(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity))
                            {
                                hasUnsavedChanges = true;
                            }
                            Pause();
                            break;
                        case "0":
                            if (ConfirmExit(
                                ref hasUnsavedChanges,
                                userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                                statusDictIds, statusDictNames, statusDictActive, statusDictCount,
                                ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count))
                            {
                                running = false;
                                Console.WriteLine("До побачення.");
                            }
                            else
                            {
                                Pause();
                            }
                            break;
                        default:
                            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                            Pause();
                            break;
                    }
                    continue;
                }

                string currentRole = roles[currentUserIndex];
                ShowMenu(logins[currentUserIndex], currentRole, hasUnsavedChanges);
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintAllOrders(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count, statusDictIds, statusDictNames, statusDictCount);
                        Pause();
                        break;
                    case "2":
                        AddOrder(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, ref count, ref nextId, Capacity, statusDictIds, statusDictNames, statusDictActive, statusDictCount, currentRole, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "3":
                        SearchOrders(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count, statusDictIds, statusDictNames, statusDictCount);
                        Pause();
                        break;
                    case "4":
                        EditOrder(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count, statusDictIds, statusDictNames, statusDictActive, statusDictCount, currentRole, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "5":
                        DeleteOrder(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, ref count, currentRole, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "6":
                        ShowPivotTable(statusIds, couriers, sums, count, statusDictIds, statusDictNames, statusDictCount);
                        Pause();
                        break;
                    case "7":
                        if (EnsureAdminRole(currentRole))
                        {
                            if (SaveAllData(
                                userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                                statusDictIds, statusDictNames, statusDictActive, statusDictCount,
                                ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count))
                            {
                                hasUnsavedChanges = false;
                            }
                        }
                        Pause();
                        break;
                    case "8":
                        if (EnsureAdminRole(currentRole))
                        {
                            bool proceedLoad = true;
                            if (hasUnsavedChanges)
                            {
                                proceedLoad = ReadYesNo("Є незбережені зміни. Завантаження з файлів їх перезапише. Продовжити? (так/ні): ");
                            }

                            if (proceedLoad)
                            {
                                string currentLogin = logins[currentUserIndex];
                                LoadAllData(
                                    userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity,
                                    statusDictIds, statusDictNames, statusDictActive, ref statusDictCount, ref nextStatusDictId, StatusCapacity,
                                    ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, ref count, ref nextId, Capacity);
                                EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity);
                                hasUnsavedChanges = false;

                                int reloadedIndex = FindTextIndex(logins, userCount, currentLogin);
                                if (reloadedIndex >= 0 && userActive[reloadedIndex])
                                {
                                    currentUserIndex = reloadedIndex;
                                }
                                else
                                {
                                    currentUserIndex = -1;
                                    Console.WriteLine("Поточний обліковий запис відсутній або неактивний у завантажених даних. Потрібен повторний вхід.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Завантаження скасовано.");
                            }
                        }
                        Pause();
                        break;
                    case "9":
                        CsvMenu(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, ref count, ref nextId, Capacity, statusDictIds, statusDictCount, currentRole, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "10":
                        ShowSummary(ids, sums, couriers, acceptedTimes, deliveryTimes, count);
                        Pause();
                        break;
                    case "11":
                        ManageStatusesMenu(statusDictIds, statusDictNames, statusDictActive, ref statusDictCount, ref nextStatusDictId, StatusCapacity, currentRole, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "12":
                        SeedSampleOrders(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, ref count, ref nextId, Capacity, statusDictIds, statusDictNames, statusDictActive, ref statusDictCount, ref nextStatusDictId, StatusCapacity, currentRole, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "13":
                        ShowAbout();
                        Pause();
                        break;
                    case "14":
                        RunEncodingExperiment();
                        Pause();
                        break;
                    case "15":
                        ChangePassword(passwordHashes, currentUserIndex, ref hasUnsavedChanges);
                        Pause();
                        break;
                    case "16":
                        Console.WriteLine($"Ви вийшли з облікового запису {logins[currentUserIndex]}.");
                        currentUserIndex = -1;
                        Pause();
                        break;
                    case "0":
                        if (ConfirmExit(
                            ref hasUnsavedChanges,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                            statusDictIds, statusDictNames, statusDictActive, statusDictCount,
                            ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count))
                        {
                            running = false;
                            Console.WriteLine("До побачення.");
                        }
                        else
                        {
                            Pause();
                        }
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string Escape(string value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(Separator) || value.Contains("\"") || value.Contains("\n") || value.Contains("\r");
            if (!needQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static string[] SplitCsvLine(string line, char separator, out bool hasUnclosedQuote)
        {
            hasUnclosedQuote = false;
            string[] buffer = new string[32];
            int fieldCount = 0;
            string current = "";
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current += '"';
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current += c;
                    }
                }
                else
                {
                    if (c == '"' && current.Length == 0)
                    {
                        inQuotes = true;
                    }
                    else if (c == separator)
                    {
                        if (fieldCount < buffer.Length) buffer[fieldCount] = current;
                        fieldCount++;
                        current = "";
                    }
                    else
                    {
                        current += c;
                    }
                }
            }

            if (inQuotes) hasUnclosedQuote = true;
            if (fieldCount < buffer.Length) buffer[fieldCount] = current;
            fieldCount++;

            int resultLength = fieldCount < buffer.Length ? fieldCount : buffer.Length;
            string[] result = new string[resultLength];
            for (int i = 0; i < resultLength; i++) result[i] = buffer[i];
            return result;
        }

        static bool TryParseDoubleUniversal(string input, out double value)
        {
            value = 0;
            if (string.IsNullOrEmpty(input)) return false;

            string normalized = input.Trim().Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                return false;
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return false;
            }

            return true;
        }

        static bool TryParseTime(string value, bool strictTwoDigits, out string formatted)
        {
            formatted = "";
            if (string.IsNullOrEmpty(value)) return false;

            string[] parts = value.Split(':');
            if (parts.Length != 2) return false;
            if (strictTwoDigits && (parts[0].Length != 2 || parts[1].Length != 2)) return false;

            if (!int.TryParse(parts[0], out int hours) || !int.TryParse(parts[1], out int minutes)) return false;
            if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59) return false;

            formatted = $"{hours:D2}:{minutes:D2}";
            return true;
        }

        static string ReadCsvPath(string prompt, string defaultFileName)
        {
            Console.Write(prompt);
            string fileName = Normalize(Console.ReadLine()).Trim('"');
            if (fileName.Length == 0) fileName = defaultFileName;
            return PathTo(fileName);
        }

        static void CsvMenu(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds,
            ref int count, ref int nextId, int capacity, int[] statusDictIds, int statusDictCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole)) return;

            Console.WriteLine("=== Обмін даними у форматі CSV ===");
            Console.WriteLine("1 - експорт замовлень у CSV");
            Console.WriteLine("2 - імпорт замовлень із CSV");
            Console.WriteLine("0 - назад");
            int action = ReadInt("Ваш вибір (0-2): ", 0, 2);
            Console.WriteLine();

            if (action == 1)
            {
                ExportCsv(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count);
            }
            else if (action == 2)
            {
                ImportCsv(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, ref count, ref nextId, capacity, statusDictIds, statusDictCount, ref hasUnsavedChanges);
            }
        }

        static void ExportCsv(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count)
        {
            string path = ReadCsvPath("Ім'я файлу для експорту (Enter для records.csv): ", "records.csv");
            string[] lines = new string[count + 1];

            lines[0] = string.Join(Separator, "Номер", "Клієнт", "Адреса", "Склад замовлення", "Сума", "Кур'єр", "Час прийняття", "Час доставки", "Статус");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(
                    Separator,
                    ids[i].ToString(),
                    Escape(clients[i]),
                    Escape(addresses[i]),
                    Escape(orderContents[i]),
                    sums[i].ToString("F2", CultureInfo.InvariantCulture),
                    Escape(couriers[i]),
                    Escape(acceptedTimes[i]),
                    Escape(deliveryTimes[i]),
                    statusIds[i].ToString());
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл не знайдено: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Папку для запису не знайдено: {path}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав доступу для запису у файл: {path}");
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"Некоректне ім'я або шлях файлу: {path}");
            }
            catch (NotSupportedException)
            {
                Console.WriteLine($"Непідтримуваний формат шляху файлу: {path}");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel.");
            }
        }

        static void ImportCsv(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds,
            ref int count, ref int nextId, int capacity, int[] statusDictIds, int statusDictCount,
            ref bool hasUnsavedChanges)
        {
            Console.WriteLine("Оберіть режим імпорту:");
            Console.WriteLine("1 - додати до існуючих записів");
            Console.WriteLine("2 - замінити існуючі записи");
            bool appendMode = (ReadInt("Ваш вибір (1-2): ", 1, 2) == 1);
            Console.WriteLine();

            if (!appendMode && count > 0)
            {
                if (!ReadYesNo($"У сховищі вже є {count} записів. Замінити їх даними з CSV? (так/ні): "))
                {
                    Console.WriteLine("Імпорт скасовано.");
                    return;
                }
            }

            string path = ReadCsvPath("Ім'я файлу для імпорту (Enter для records.csv): ", "records.csv");
            string[] lines;

            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл не знайдено: {path}");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Папку не знайдено: {path}");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав доступу до файлу: {path}");
                return;
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"Некоректне ім'я або шлях файлу: {path}");
                return;
            }
            catch (NotSupportedException)
            {
                Console.WriteLine($"Непідтримуваний формат шляху файлу: {path}");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або іншій програмі.");
                return;
            }

            if (lines.Length == 0)
            {
                Console.WriteLine("Файл порожній.");
                return;
            }

            int maxCanAccept = appendMode ? (capacity - count) : capacity;
            int[] tempIds = new int[capacity];
            string[] tempClients = new string[capacity];
            string[] tempAddresses = new string[capacity];
            string[] tempContents = new string[capacity];
            double[] tempSums = new double[capacity];
            string[] tempCouriers = new string[capacity];
            string[] tempAccepted = new string[capacity];
            string[] tempDelivered = new string[capacity];
            int[] tempStatuses = new int[capacity];

            string[] errors = new string[lines.Length];
            int errorCount = 0;
            int readCount = 0;
            int acceptedCount = 0;
            int overflowCount = 0;
            int maxId = 0;
            bool headerChecked = false;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;

                string[] parts = SplitCsvLine(lines[i], Separator[0], out bool hasUnclosedQuote);

                if (!headerChecked)
                {
                    headerChecked = true;
                    int headerTestId;
                    if (!hasUnclosedQuote && parts.Length > 0 && !int.TryParse(parts[0].Trim(), out headerTestId))
                    {
                        continue;
                    }
                }

                readCount++;
                int lineNumber = i + 1;
                string err = "";

                if (hasUnclosedQuote) err = "незакриті лапки";
                else if (parts.Length != 9) err = $"полів {parts.Length} замість 9";

                int id = 0;
                double sum = 0;
                int statusId = 0;
                string client = "";
                string address = "";
                string content = "";
                string courier = "";
                string acceptedTime = "";
                string deliveryTime = "";

                if (err.Length == 0)
                {
                    string idText = parts[0].Trim();
                    string sumText = parts[4].Trim();
                    string statusText = parts[8].Trim();
                    client = Normalize(parts[1]);
                    address = Normalize(parts[2]);
                    content = Normalize(parts[3]);
                    courier = Normalize(parts[5]);
                    acceptedTime = Normalize(parts[6]);
                    deliveryTime = Normalize(parts[7]);

                    if (!int.TryParse(idText, out id)) err = $"«{idText}» не є числом";
                    else if (id <= 0) err = "номер замовлення має бути додатним";
                    else if (FindIntIndex(tempIds, acceptedCount, id) != -1 || (appendMode && FindIntIndex(ids, count, id) != -1)) err = $"дубльований номер замовлення {id}";
                    else if (client.Length == 0) err = "порожнє поле клієнта";
                    else if (address.Length == 0) err = "порожня адреса доставки";
                    else if (content.Length == 0) err = "порожній склад замовлення";
                    else if (!TryParseDoubleUniversal(sumText, out sum)) err = $"сума «{sumText}» не є коректним числом";
                    else if (sum < 0.01 || sum > 100000.0) err = "сума має бути в межах від 0.01 до 100000.00";
                    else if (courier.Length == 0) err = "порожнє поле кур'єра";
                    else if (!TryParseTime(acceptedTime, true, out acceptedTime)) err = $"час прийняття «{Normalize(parts[6])}» не є коректним (ГГ:ХХ)";
                    else if (!TryParseTime(deliveryTime, true, out deliveryTime)) err = $"час доставки «{Normalize(parts[7])}» не є коректним (ГГ:ХХ)";
                    else if (!int.TryParse(statusText, out statusId)) err = $"код статусу «{statusText}» не є числом";
                    else if (FindIntIndex(statusDictIds, statusDictCount, statusId) == -1) err = $"статус із кодом {statusId} не знайдено в довіднику";
                }

                if (err.Length > 0)
                {
                    errors[errorCount] = $"рядок {lineNumber}: {err}";
                    errorCount++;
                    continue;
                }

                if (acceptedCount >= maxCanAccept)
                {
                    overflowCount++;
                    continue;
                }

                tempIds[acceptedCount] = id;
                tempClients[acceptedCount] = client;
                tempAddresses[acceptedCount] = address;
                tempContents[acceptedCount] = content;
                tempSums[acceptedCount] = sum;
                tempCouriers[acceptedCount] = courier;
                tempAccepted[acceptedCount] = acceptedTime;
                tempDelivered[acceptedCount] = deliveryTime;
                tempStatuses[acceptedCount] = statusId;

                if (id > maxId) maxId = id;
                acceptedCount++;
            }

            if (acceptedCount > 0)
            {
                int startIndex = appendMode ? count : 0;
                for (int i = 0; i < acceptedCount; i++)
                {
                    ids[startIndex + i] = tempIds[i];
                    clients[startIndex + i] = tempClients[i];
                    addresses[startIndex + i] = tempAddresses[i];
                    orderContents[startIndex + i] = tempContents[i];
                    sums[startIndex + i] = tempSums[i];
                    couriers[startIndex + i] = tempCouriers[i];
                    acceptedTimes[startIndex + i] = tempAccepted[i];
                    deliveryTimes[startIndex + i] = tempDelivered[i];
                    statusIds[startIndex + i] = tempStatuses[i];
                }

                if (appendMode)
                {
                    count += acceptedCount;
                    if (maxId >= nextId) nextId = maxId + 1;
                }
                else
                {
                    count = acceptedCount;
                    nextId = maxId + 1;
                }
                hasUnsavedChanges = true;
            }

            Console.WriteLine();
            Console.WriteLine($"Режим імпорту: {(appendMode ? "додати" : "замінити")}");
            Console.WriteLine($"Прочитано рядків: {readCount}");
            Console.WriteLine($"Прийнято: {acceptedCount}");
            Console.WriteLine($"Відкинуто через помилки: {errorCount}");
            if (overflowCount > 0) Console.WriteLine($"Не вмістилося через переповнення сховища (місткість {capacity}): {overflowCount}");
            for (int i = 0; i < errorCount; i++) Console.WriteLine($"  {errors[i]}");
            if (!appendMode && acceptedCount == 0) Console.WriteLine("Жодного коректного запису не знайдено — попередні дані залишено без змін.");
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = Normalize(Console.ReadLine()).ToLower();
                if (answer == "так") return true;
                if (answer == "ні") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static bool ConfirmExit(
            ref bool hasUnsavedChanges,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
            int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount,
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count)
        {
            if (!hasUnsavedChanges) return true;
            if (!ReadYesNo("Є незбережені зміни. Зберегти дані перед виходом? (так/ні): ")) return true;

            bool allSaved = SaveAllData(
                userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                statusDictIds, statusDictNames, statusDictActive, statusDictCount,
                ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count);

            if (allSaved)
            {
                hasUnsavedChanges = false;
                return true;
            }
            return ReadYesNo("Не всі файли вдалося зберегти. Усе одно вийти без збереження? (так/ні): ");
        }

        static bool SaveAllData(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
            int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount,
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count)
        {
            bool usersSaved = SaveUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
            bool categoriesSaved = SaveCategories(statusDictIds, statusDictNames, statusDictActive, statusDictCount);
            bool recordsSaved = SaveRecords(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count);
            return usersSaved && categoriesSaved && recordsSaved;
        }

        static void LoadAllData(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int userCapacity,
            int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, ref int statusDictCount, ref int nextStatusDictId, int statusCapacity,
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, ref int count, ref int nextId, int capacity)
        {
            LoadUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, userCapacity);
            LoadCategories(statusDictIds, statusDictNames, statusDictActive, ref statusDictCount, ref nextStatusDictId, statusCapacity);
            LoadRecords(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, ref count, ref nextId, capacity, statusDictIds, statusDictCount);
        }

        static bool SaveUsers(int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, int userCount)
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i] + ";" + logins[i] + ";" + passwordHashes[i] + ";" + fullNames[i] + ";" + roles[i] + ";" + userActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount} ({path}).");
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав доступу для збереження користувачів: {path}");
                return false;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
                return false;
            }
        }

        static void LoadUsers(int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int userCapacity)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                userCount = 0;
                nextUserId = 1;
                Console.WriteLine("Файл користувачів не знайдено, починаємо з початкового списку користувачів.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав доступу для читання файлу користувачів: {path}");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл користувачів: {e.Message}");
                return;
            }

            userCount = 0;
            int maxId = 0;
            int skipped = 0;
            bool overflow = false;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount == userCapacity) { overflow = true; break; }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6) { skipped++; continue; }

                bool okId = int.TryParse(parts[0].Trim(), out int id) && id > 0;
                string login = Normalize(parts[1]);
                bool okHash = int.TryParse(parts[2].Trim(), out int hash);
                string fullName = Normalize(parts[3]);
                string role = Normalize(parts[4]);
                bool okActive = bool.TryParse(parts[5].Trim(), out bool active);
                bool okRole = (role == "адміністратор" || role == "користувач");

                if (!okId || login.Length < 3 || login.Contains(" ") || !okHash || fullName.Length == 0 || !okRole || !okActive)
                {
                    skipped++;
                    continue;
                }

                if (FindIntIndex(userIds, userCount, id) != -1 || FindTextIndex(logins, userCount, login) != -1)
                {
                    skipped++;
                    continue;
                }

                userIds[userCount] = id;
                logins[userCount] = login;
                passwordHashes[userCount] = hash;
                fullNames[userCount] = fullName;
                roles[userCount] = role;
                userActive[userCount] = active;
                if (id > maxId) maxId = id;
                userCount++;
            }

            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
            if (skipped > 0) Console.WriteLine($"Пропущено пошкоджених рядків у users.txt: {skipped}.");
            if (overflow) Console.WriteLine($"Увага: досягнуто максимальної місткості користувачів ({userCapacity}), решту рядків не завантажено.");
        }

        static bool SaveCategories(int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount)
        {
            string path = PathTo("categories.txt");
            string[] lines = new string[statusDictCount];
            for (int i = 0; i < statusDictCount; i++)
            {
                lines[i] = statusDictIds[i] + ";" + statusDictNames[i] + ";" + statusDictActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено статусів довідника: {statusDictCount} ({path}).");
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав доступу для збереження довідника статусів: {path}");
                return false;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти довідник статусів: {e.Message}");
                return false;
            }
        }

        static void LoadCategories(int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, ref int statusDictCount, ref int nextStatusDictId, int statusCapacity)
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                statusDictCount = 0;
                nextStatusDictId = 1;
                Console.WriteLine("Файл довідника статусів не знайдено, починаємо з порожнього довідника.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав доступу для читання довідника статусів: {path}");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл довідника статусів: {e.Message}");
                return;
            }

            statusDictCount = 0;
            int maxId = 0;
            int skipped = 0;
            bool overflow = false;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (statusDictCount == statusCapacity) { overflow = true; break; }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3) { skipped++; continue; }

                bool okId = int.TryParse(parts[0].Trim(), out int id) && id > 0;
                string name = Normalize(parts[1]);
                bool okActive = bool.TryParse(parts[2].Trim(), out bool active);

                if (!okId || name.Length < 2 || !okActive) { skipped++; continue; }
                if (FindIntIndex(statusDictIds, statusDictCount, id) != -1 || FindTextIndex(statusDictNames, statusDictCount, name) != -1) { skipped++; continue; }

                statusDictIds[statusDictCount] = id;
                statusDictNames[statusDictCount] = name;
                statusDictActive[statusDictCount] = active;
                if (id > maxId) maxId = id;
                statusDictCount++;
            }

            nextStatusDictId = maxId + 1;
            Console.WriteLine($"Завантажено статусів довідника: {statusDictCount}.");
            if (skipped > 0) Console.WriteLine($"Пропущено пошкоджених рядків у categories.txt: {skipped}.");
            if (overflow) Console.WriteLine($"Увага: досягнуто максимальної місткості довідника ({statusCapacity}), решту рядків не завантажено.");
        }

        static bool SaveRecords(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count)
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";" + Escape(clients[i]) + ";" + Escape(addresses[i]) + ";" + Escape(orderContents[i]) + ";"
                    + sums[i].ToString(CultureInfo.InvariantCulture) + ";" + Escape(couriers[i]) + ";"
                    + Escape(acceptedTimes[i]) + ";" + Escape(deliveryTimes[i]) + ";" + statusIds[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено замовлень: {count} ({path}).");
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав доступу для збереження замовлень: {path}");
                return false;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти замовлення: {e.Message}");
                return false;
            }
        }

        static void LoadRecords(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds,
            ref int count, ref int nextId, int capacity, int[] statusDictIds, int statusDictCount)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                count = 0;
                nextId = 1;
                Console.WriteLine("Файл даних замовлень не знайдено, починаємо з порожнього сховища.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав доступу для читання файлу замовлень: {path}");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл замовлень: {e.Message}");
                return;
            }

            count = 0;
            int maxId = 0;
            int skipped = 0;
            bool overflow = false;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count == capacity) { overflow = true; break; }

                string[] parts = SplitCsvLine(lines[i], ';', out bool hasUnclosedQuote);
                if (hasUnclosedQuote || parts.Length != 9) { skipped++; continue; }

                bool okId = int.TryParse(parts[0].Trim(), out int id) && id > 0;
                string client = Normalize(parts[1]);
                string address = Normalize(parts[2]);
                string content = Normalize(parts[3]);
                bool okSum = TryParseDoubleUniversal(parts[4].Trim(), out double sum) && sum >= 0.01 && sum <= 100000.0;
                string courier = Normalize(parts[5]);
                bool okAccepted = TryParseTime(Normalize(parts[6]), false, out string acceptedTime);
                bool okDelivery = TryParseTime(Normalize(parts[7]), false, out string deliveryTime);
                bool okStatus = int.TryParse(parts[8].Trim(), out int statusId) && statusId > 0 && FindIntIndex(statusDictIds, statusDictCount, statusId) != -1;

                if (!okId || client.Length == 0 || address.Length == 0 || content.Length == 0 || !okSum || courier.Length == 0 || !okAccepted || !okDelivery || !okStatus)
                {
                    skipped++;
                    continue;
                }

                if (FindIntIndex(ids, count, id) != -1) { skipped++; continue; }

                ids[count] = id;
                clients[count] = client;
                addresses[count] = address;
                orderContents[count] = content;
                sums[count] = sum;
                couriers[count] = courier;
                acceptedTimes[count] = acceptedTime;
                deliveryTimes[count] = deliveryTime;
                statusIds[count] = statusId;
                if (id > maxId) maxId = id;
                count++;
            }

            nextId = maxId + 1;
            Console.WriteLine($"Завантажено замовлень: {count}.");
            if (skipped > 0) Console.WriteLine($"Пропущено пошкоджених рядків у records.txt: {skipped}.");
            if (overflow) Console.WriteLine($"Увага: досягнуто максимальної місткості сховища ({capacity}), решту рядків не завантажено.");
        }

        static int FindIntIndex(int[] arr, int count, int target)
        {
            for (int i = 0; i < count; i++)
            {
                if (arr[i] == target) return i;
            }
            return -1;
        }

        static int FindTextIndex(string[] arr, int count, string target)
        {
            string targetLower = target.ToLower();
            for (int i = 0; i < count; i++)
            {
                if (arr[i].ToLower() == targetLower) return i;
            }
            return -1;
        }

        static bool IsAdmin(string role)
        {
            return role == "адміністратор";
        }

        static bool EnsureAdminRole(string role)
        {
            if (!IsAdmin(role))
            {
                Console.WriteLine("Доступ заборонено: ця дія доступна лише адміністратору.");
                return false;
            }
            return true;
        }

        static void ShowAuthMenu(bool hasUnsavedChanges)
        {
            Console.WriteLine("=== Доставка їжі: вхід у систему ===");
            if (hasUnsavedChanges) Console.WriteLine("Увага: є незбережені зміни.");
            Console.WriteLine("1 - увійти");
            Console.WriteLine("2 - зареєструватися");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        static void ShowMenu(string login, string role, bool hasUnsavedChanges)
        {
            Console.WriteLine("=== Доставка їжі ===");
            string unsavedMark = hasUnsavedChanges ? " [є незбережені зміни]" : "";
            Console.WriteLine($"Користувач: {login} ({role}){unsavedMark}");
            Console.WriteLine("1 - показати всі замовлення");
            if (IsAdmin(role)) Console.WriteLine("2 - додати замовлення");
            Console.WriteLine("3 - знайти за умовою");
            if (IsAdmin(role))
            {
                Console.WriteLine("4 - змінити замовлення");
                Console.WriteLine("5 - видалити замовлення");
            }
            Console.WriteLine("6 - зведена таблиця");
            if (IsAdmin(role))
            {
                Console.WriteLine("7 - зберегти у файл");
                Console.WriteLine("8 - завантажити з файлу");
                Console.WriteLine("9 - експорт та імпорт CSV");
            }
            Console.WriteLine("10 - підсумки");
            if (IsAdmin(role))
            {
                Console.WriteLine("11 - довідник статусів");
                Console.WriteLine("12 - заповнити тестовими записами");
            }
            Console.WriteLine("13 - довідка про програму");
            Console.WriteLine("14 - дослід кодів символів та UTF-8");
            Console.WriteLine("15 - змінити пароль");
            Console.WriteLine("16 - вийти з облікового запису");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Write("\x1b[3J");
            Console.Clear();
        }

        static void EnsureDefaultAdmin(int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int userCapacity)
        {
            if (userCount == 0 && userCapacity > 0)
            {
                userIds[0] = nextUserId;
                logins[0] = "admin";
                passwordHashes[0] = PasswordHash("admin123");
                fullNames[0] = "Адміністратор Системи";
                roles[0] = "адміністратор";
                userActive[0] = true;
                userCount = 1;
                nextUserId++;
                Console.WriteLine("Створено початкового адміністратора (логін: admin, пароль: admin123).");
            }
        }

        static bool RegisterUser(int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int userCapacity)
        {
            if (userCount == userCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadLogin("Логін (3-20 символів, без пробілів): ", 3, 20);
            if (FindTextIndex(logins, userCount, login) != -1)
            {
                Console.WriteLine("Помилка: такий логін уже зайнятий.");
                return false;
            }

            string password = ReadPassword("Пароль (щонайменше 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Помилка: пароль закороткий (потрібно щонайменше 4 символи).");
                return false;
            }

            string fullName = ReadTextField("Прізвище та ім'я: ", 2, 40, 1, false, "");

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;

            Console.WriteLine($"\nКористувача «{login}» успішно зареєстровано з роллю «користувач».");
            return true;
        }

        static int LoginUser(string[] logins, int[] passwordHashes, bool[] userActive, int userCount)
        {
            string login = ReadTextField("Логін: ", 1, 20, 0, false, "");
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            int index = FindTextIndex(logins, userCount, login);
            if (index >= 0 && passwordHashes[index] == hash && userActive[index])
            {
                return index;
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int[] passwordHashes, int currentUserIndex, ref bool hasUnsavedChanges)
        {
            string currentPassword = ReadPassword("Поточний пароль: ");
            if (PasswordHash(currentPassword) != passwordHashes[currentUserIndex])
            {
                Console.WriteLine("Помилка: поточний пароль неправильний.");
                return;
            }

            string newPassword = ReadPassword("Новий пароль (щонайменше 4 символи): ");
            if (newPassword.Length < 4)
            {
                Console.WriteLine("Помилка: новий пароль закороткий (потрібно щонайменше 4 символи).");
                return;
            }

            string confirmPassword = ReadPassword("Повторіть новий пароль: ");
            if (newPassword != confirmPassword)
            {
                Console.WriteLine("Помилка: нові паролі не збігаються.");
                return;
            }

            passwordHashes[currentUserIndex] = PasswordHash(newPassword);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        static string ReadLogin(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (value.Length < minLength || value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: довжина логіна має бути від {minLength} до {maxLength} символів.");
                    continue;
                }
                if (value.Contains(" "))
                {
                    Console.WriteLine("Помилка: логін не може містити пробілів.");
                    continue;
                }

                bool validChars = true;
                for (int i = 0; i < value.Length; i++)
                {
                    char c = value[i];
                    if (!char.IsLetterOrDigit(c) && c != '_' && c != '.' && c != '-')
                    {
                        validChars = false;
                        break;
                    }
                }
                if (!validChars)
                {
                    Console.WriteLine("Помилка: логін може містити лише літери, цифри, крапку, дефіс або підкреслення.");
                    continue;
                }
                return value;
            }
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++) hash = hash * 31 + (int)password[i];
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (char.IsControl(key.KeyChar)) continue;

                password += key.KeyChar;
                Console.Write("*");
            }
        }

        static void RunEncodingExperiment()
        {
            string text = ReadLineSafe("Введіть рядок для дослідження кодів символів: ");
            if (text.Length == 0)
            {
                Console.WriteLine("Рядок порожній. Немає символів для аналізу.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Символ",-12} {"Код Unicode",14} {"Байтів у UTF-8",16}");
            Console.WriteLine(new string('-', 44));

            int codePointCount = 0;
            for (int i = 0; i < text.Length; i++)
            {
                string symbolText;
                int codePoint;
                if (char.IsSurrogatePair(text, i))
                {
                    codePoint = char.ConvertToUtf32(text, i);
                    symbolText = char.ConvertFromUtf32(codePoint);
                    i++;
                }
                else
                {
                    codePoint = (int)text[i];
                    symbolText = text[i].ToString();
                }

                int utf8Bytes = Encoding.UTF8.GetByteCount(symbolText);
                string displaySymbol = symbolText == " " ? "[пробіл]" : symbolText;
                Console.WriteLine($"{displaySymbol,-12} {codePoint,14} {utf8Bytes,16}");
                codePointCount++;
            }

            Console.WriteLine(new string('-', 44));
            Console.WriteLine($"Кількість символів (text.Length): {text.Length}");
            Console.WriteLine($"Кількість кодових позицій Unicode: {codePointCount}");
            Console.WriteLine($"Підсумковий розмір у UTF-8 (байтів): {Encoding.UTF8.GetByteCount(text)}");
        }

        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  ")) result = result.Replace("  ", " ");
            return result;
        }

        static string Fit(string value, int width)
        {
            if (value == null) value = "";
            if (width <= 1) return value.Length > 0 ? "…" : "";
            if (value.Length <= width) return value.PadRight(width);
            return value.Substring(0, width - 1) + "…";
        }

        static bool IsValidFieldChars(string value, int fieldKind)
        {
            if (string.IsNullOrEmpty(value)) return false;
            if (fieldKind == 0) return true;

            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (fieldKind == 1)
                {
                    if (c != ' ' && c != '-' && c != '\'' && c != '’') return false;
                }
                else if (fieldKind == 2)
                {
                    if (!char.IsDigit(c) && c != ' ' && c != '.' && c != ',' && c != '-' && c != '/' && c != '№' && c != '\'' && c != '’') return false;
                }
                else if (fieldKind == 3)
                {
                    if (!char.IsDigit(c) && c != ' ' && c != ',' && c != '.' && c != '-' && c != '(' && c != ')' && c != '+' && c != '/' && c != '\'' && c != '’' && c != '%' && c != ';' && c != '"') return false;
                }
            }
            return letterCount >= 2;
        }

        static bool MatchesText(string source, string query, bool startsWithOnly)
        {
            if (source == null || query == null) return false;
            string sourceLower = source.ToLower();
            string queryLower = query.ToLower();
            if (startsWithOnly) return sourceLower.StartsWith(queryLower);
            return sourceLower.Contains(queryLower);
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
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

        static double ReadDoubleField(string prompt, double min, double max, bool allowEmpty, double currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (allowEmpty && input.Length == 0) return currentValue;

                if (!TryParseDoubleUniversal(input, out double value))
                {
                    Console.WriteLine("Помилка: введіть коректне скінченне число.");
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

        static string ReadTextField(string prompt, int minLength, int maxLength, int fieldKind, bool allowEmpty, string currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (allowEmpty && value.Length == 0) return currentValue;

                if (value.Length < minLength || value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: довжина має бути від {minLength} до {maxLength} символів.");
                    continue;
                }
                if (!IsValidFieldChars(value, fieldKind))
                {
                    if (fieldKind == 1) Console.WriteLine("Помилка: дозволені лише літери (щонайменше дві), пробіли, дефіси та апострофи.");
                    else if (fieldKind == 2) Console.WriteLine("Помилка: адреса має містити щонайменше дві літери та лише дозволені символи.");
                    else Console.WriteLine("Помилка: склад замовлення має містити щонайменше дві літери без заборонених символів.");
                    continue;
                }
                return value;
            }
        }

        static string ReadTimeField(string prompt, bool allowEmpty, string currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (allowEmpty && input.Length == 0) return currentValue;

                if (TryParseTime(input, false, out string formatted)) return formatted;
                Console.WriteLine("Помилка: введіть коректний час у форматі ГГ:ХХ (години 0-23, хвилини 0-59).");
            }
        }

        static string GetStatusName(int[] statusDictIds, string[] statusDictNames, int statusDictCount, int id)
        {
            int index = FindIntIndex(statusDictIds, statusDictCount, id);
            if (index >= 0) return statusDictNames[index];
            return "(невідомий)";
        }

        static bool HasActiveStatuses(bool[] statusDictActive, int statusDictCount)
        {
            for (int i = 0; i < statusDictCount; i++)
            {
                if (statusDictActive[i]) return true;
            }
            return false;
        }

        static int GetFallbackStatusId(int[] statusDictIds, bool[] statusDictActive, int statusDictCount)
        {
            for (int i = 0; i < statusDictCount; i++)
            {
                if (statusDictActive[i]) return statusDictIds[i];
            }
            if (statusDictCount > 0) return statusDictIds[0];
            return -1;
        }

        static void PrintActiveStatuses(int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount)
        {
            Console.WriteLine("Доступні активні статуси:");
            for (int i = 0; i < statusDictCount; i++)
            {
                if (statusDictActive[i]) Console.WriteLine($"  {statusDictIds[i]} - {statusDictNames[i]}");
            }
        }

        static int ReadStatusIdField(string prompt, int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount, bool allowEmpty, int currentValue)
        {
            if (HasActiveStatuses(statusDictActive, statusDictCount))
            {
                PrintActiveStatuses(statusDictIds, statusDictNames, statusDictActive, statusDictCount);
            }

            while (true)
            {
                Console.Write(prompt);
                string trimmed = Normalize(Console.ReadLine());
                if (allowEmpty && trimmed.Length == 0) return currentValue;

                if (!int.TryParse(trimmed, out int chosenId) || chosenId < 1)
                {
                    Console.WriteLine("Помилка: введіть додатне ціле число.");
                    continue;
                }

                int index = FindIntIndex(statusDictIds, statusDictCount, chosenId);
                if (index == -1)
                {
                    Console.WriteLine("Помилка: статусу з таким кодом немає в довіднику.");
                    continue;
                }
                if (!statusDictActive[index])
                {
                    Console.WriteLine($"Помилка: статус «{statusDictNames[index]}» вимкнено і недоступний для вибору.");
                    continue;
                }
                return chosenId;
            }
        }

        static void ManageStatusesMenu(int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, ref int statusDictCount, ref int nextStatusDictId, int statusCapacity, string currentRole, ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole)) return;

            Console.WriteLine("=== Довідник статусів ===");
            Console.WriteLine("1 - показати всі статуси");
            Console.WriteLine("2 - додати статус");
            Console.WriteLine("3 - вимкнути статус");
            Console.WriteLine("0 - назад");
            int action = ReadInt("Ваш вибір (0-3): ", 0, 3);
            Console.WriteLine();

            if (action == 1) PrintAllStatuses(statusDictIds, statusDictNames, statusDictActive, statusDictCount);
            else if (action == 2) AddStatus(statusDictIds, statusDictNames, statusDictActive, ref statusDictCount, ref nextStatusDictId, statusCapacity, ref hasUnsavedChanges);
            else if (action == 3) DisableStatus(statusDictIds, statusDictNames, statusDictActive, statusDictCount, ref hasUnsavedChanges);
        }

        static void PrintAllStatuses(int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount)
        {
            if (statusDictCount == 0)
            {
                Console.WriteLine("Довідник статусів порожній.");
                return;
            }

            Console.WriteLine($"{"Код",4} {Fit("Назва статусу", 22)} {"Стан",-12}");
            Console.WriteLine(new string('-', 40));
            for (int i = 0; i < statusDictCount; i++)
            {
                string state = statusDictActive[i] ? "активний" : "вимкнений";
                Console.WriteLine($"{statusDictIds[i],4} {Fit(statusDictNames[i], 22)} {state,-12}");
            }
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Усього позицій у довіднику: {statusDictCount}.");
        }

        static void AddStatus(int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, ref int statusDictCount, ref int nextStatusDictId, int statusCapacity, ref bool hasUnsavedChanges)
        {
            if (statusDictCount == statusCapacity)
            {
                Console.WriteLine("Довідник статусів заповнений.");
                return;
            }

            string name = ReadTextField("Назва статусу: ", 2, 30, 1, false, "");
            if (FindTextIndex(statusDictNames, statusDictCount, name) != -1)
            {
                Console.WriteLine("Помилка: такий статус уже є в довіднику.");
                return;
            }

            statusDictIds[statusDictCount] = nextStatusDictId;
            statusDictNames[statusDictCount] = name;
            statusDictActive[statusDictCount] = true;
            statusDictCount++;
            nextStatusDictId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Додано статус №{statusDictIds[statusDictCount - 1]}: «{name}».");
        }

        static void DisableStatus(int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount, ref bool hasUnsavedChanges)
        {
            if (statusDictCount == 0)
            {
                Console.WriteLine("Довідник статусів порожній.");
                return;
            }

            PrintAllStatuses(statusDictIds, statusDictNames, statusDictActive, statusDictCount);
            Console.WriteLine();

            int id = ReadInt("Введіть код статусу для вимкнення: ", 1, int.MaxValue);
            int index = FindIntIndex(statusDictIds, statusDictCount, id);
            if (index == -1)
            {
                Console.WriteLine($"Статус із кодом {id} не знайдено.");
                return;
            }
            if (!statusDictActive[index])
            {
                Console.WriteLine($"Статус «{statusDictNames[index]}» уже вимкнено.");
                return;
            }

            statusDictActive[index] = false;
            hasUnsavedChanges = true;
            Console.WriteLine($"Статус «{statusDictNames[index]}» вимкнено. Старі замовлення збережуть його назву.");
        }

        static void ShowPivotTable(int[] statusIds, string[] couriers, double[] sums, int count, int[] statusDictIds, string[] statusDictNames, int statusDictCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище замовлень порожнє. Немає даних для зведеної таблиці.");
                return;
            }
            if (statusDictCount == 0)
            {
                Console.WriteLine("Довідник статусів порожній. Немає рядків для зведеної таблиці.");
                return;
            }

            Console.WriteLine("Оберіть режим зведеної таблиці:");
            Console.WriteLine("1 - кількість замовлень");
            Console.WriteLine("2 - сума замовлень (грн)");
            bool sumMode = (ReadInt("Ваш вибір (1-2): ", 1, 2) == 2);
            Console.WriteLine();

            string[] uniqueCouriers = new string[count];
            int uniqueCourierCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (FindTextIndex(uniqueCouriers, uniqueCourierCount, couriers[i]) == -1)
                {
                    uniqueCouriers[uniqueCourierCount] = couriers[i];
                    uniqueCourierCount++;
                }
            }

            double[,] grid = BuildPivotGrid(statusIds, couriers, sums, count, statusDictIds, statusDictCount, uniqueCouriers, uniqueCourierCount, sumMode);
            PrintPivotTable(grid, statusDictNames, uniqueCouriers, sumMode);
        }

        static double[,] BuildPivotGrid(int[] statusIds, string[] couriers, double[] sums, int count, int[] statusDictIds, int statusDictCount, string[] uniqueCouriers, int uniqueCourierCount, bool sumMode)
        {
            double[,] grid = new double[statusDictCount, uniqueCourierCount];
            for (int k = 0; k < count; k++)
            {
                int row = FindIntIndex(statusDictIds, statusDictCount, statusIds[k]);
                int col = FindTextIndex(uniqueCouriers, uniqueCourierCount, couriers[k]);
                if (row >= 0 && col >= 0)
                {
                    grid[row, col] += sumMode ? sums[k] : 1;
                }
            }
            return grid;
        }

        static void PrintPivotTable(double[,] grid, string[] statusDictNames, string[] uniqueCouriers, bool sumMode)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            int totalWidth = 18 + cols * 16 + 14;

            Console.WriteLine(sumMode ? "=== Зведена таблиця: сума замовлень (грн) ===" : "=== Зведена таблиця: кількість замовлень ===");
            Console.Write(Fit("Статус", 18));
            for (int j = 0; j < cols; j++) Console.Write($"{Fit(uniqueCouriers[j], 15),16}");
            Console.WriteLine($"{"Разом",14}");
            Console.WriteLine(new string('-', totalWidth));

            double[] colTotals = new double[cols];
            double grandTotal = 0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                Console.Write(Fit(statusDictNames[i], 18));
                for (int j = 0; j < cols; j++)
                {
                    double val = grid[i, j];
                    rowTotal += val;
                    colTotals[j] += val;
                    Console.Write(sumMode ? $"{val,16:F2}" : $"{val,16:F0}");
                }
                grandTotal += rowTotal;
                Console.WriteLine(sumMode ? $"{rowTotal,14:F2}" : $"{rowTotal,14:F0}");
            }

            Console.WriteLine(new string('-', totalWidth));
            Console.Write(Fit("Разом", 18));
            double sumOfColTotals = 0;
            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                Console.Write(sumMode ? $"{colTotals[j],16:F2}" : $"{colTotals[j],16:F0}");
            }

            if (sumMode)
            {
                Console.WriteLine($"{grandTotal,14:F2}");
                Console.WriteLine($"\nПеревірка підсумків: сума підсумків рядків = {grandTotal:F2} грн, сума підсумків стовпців = {sumOfColTotals:F2} грн (збігаються).");
            }
            else
            {
                Console.WriteLine($"{grandTotal,14:F0}");
                Console.WriteLine($"\nПеревірка підсумків: сума підсумків рядків = {grandTotal:F0}, сума підсумків стовпців = {sumOfColTotals:F0} (збігаються).");
            }
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Доставка їжі");
            Console.WriteLine("Головна сутність: Замовлення (9 полів)");
            Console.WriteLine("Довідник: Статус");
            Console.WriteLine("Користувачі: облікові записи з ролями\n");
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

        static void AddOrder(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds,
            ref int count, ref int nextId, int capacity,
            int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole)) return;
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }
            if (!HasActiveStatuses(statusDictActive, statusDictCount))
            {
                Console.WriteLine("Довідник статусів порожній або немає активних статусів. Спочатку додайте статус у довіднику.");
                return;
            }

            ids[count] = nextId;
            clients[count] = ReadTextField("Клієнт: ", 2, 40, 1, false, "");
            addresses[count] = ReadTextField("Адреса доставки: ", 4, 60, 2, false, "");
            orderContents[count] = ReadTextField("Склад замовлення: ", 3, 80, 3, false, "");
            sums[count] = ReadDoubleField("Сума замовлення (грн): ", 0.01, 100000.0, false, 0);
            couriers[count] = ReadTextField("Кур'єр: ", 2, 40, 1, false, "");
            acceptedTimes[count] = ReadTimeField("Час прийняття (ГГ:ХХ): ", false, "");
            deliveryTimes[count] = ReadTimeField("Час доставки (ГГ:ХХ): ", false, "");
            statusIds[count] = ReadStatusIdField("Оберіть код статусу: ", statusDictIds, statusDictNames, statusDictActive, statusDictCount, false, 0);

            count++;
            nextId++;
            hasUnsavedChanges = true;
            Console.WriteLine($"\nДодано замовлення №{ids[count - 1]}.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",3} {Fit("Клієнт", 16)} {Fit("Адреса", 18)} {Fit("Склад замовлення", 22)} {"Сума",9} {Fit("Кур'єр", 15)} {"Прийнято",9} {"Доставл.",9} {Fit("Статус", 14)}");
            Console.WriteLine(new string('-', 123));
        }

        static void PrintOrderRow(int id, string client, string address, string content, double sum, string courier, string acceptedTime, string deliveryTime, string statusName)
        {
            Console.WriteLine($"{id,3} {Fit(client, 16)} {Fit(address, 18)} {Fit(content, 22)} {sum,9:F2} {Fit(courier, 15)} {acceptedTime,9} {deliveryTime,9} {Fit(statusName, 14)}");
        }

        static void SearchOrders(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count,
            int[] statusDictIds, string[] statusDictNames, int statusDictCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Шукати нічого.");
                return;
            }

            Console.WriteLine("Оберіть спосіб пошуку:");
            Console.WriteLine("1 - за частиною імені клієнта");
            Console.WriteLine("2 - за частиною імені кур'єра");
            Console.WriteLine("3 - за діапазоном суми замовлення (від і до)");
            Console.WriteLine("4 - за всіма текстовими полями одразу");
            int mode = ReadInt("Ваш вибір (1-4): ", 1, 4);
            Console.WriteLine();

            if (mode == 1 || mode == 2)
            {
                string prompt = mode == 1 ? "Введіть частину імені клієнта: " : "Введіть частину імені кур'єра: ";
                string query = Normalize(ReadLineSafe(prompt));
                if (query.Length == 0) { Console.WriteLine("Нічого шукати."); return; }

                bool startsWithOnly = ReadStartsWithMode();
                string[] targetField = mode == 1 ? clients : couriers;
                SearchByTextField(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count, targetField, query, startsWithOnly, statusDictIds, statusDictNames, statusDictCount);
            }
            else if (mode == 3)
            {
                double from = ReadDoubleField("Мінімальна сума замовлення (грн): ", 0.0, 100000.0, false, 0);
                double to = ReadDoubleField("Максимальна сума замовлення (грн): ", 0.0, 100000.0, false, 0);
                SearchBySumRange(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count, from, to, statusDictIds, statusDictNames, statusDictCount);
            }
            else
            {
                string query = Normalize(ReadLineSafe("Введіть пошуковий запит: "));
                if (query.Length == 0) { Console.WriteLine("Нічого шукати."); return; }

                bool startsWithOnly = ReadStartsWithMode();
                SearchAcrossAllTextFields(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count, query, startsWithOnly, statusDictIds, statusDictNames, statusDictCount);
            }
        }

        static bool ReadStartsWithMode()
        {
            Console.WriteLine("Оберіть режим збігу:");
            Console.WriteLine("1 - будь-де в рядку");
            Console.WriteLine("2 - тільки з початку значення");
            int matchMode = ReadInt("Ваш вибір (1-2): ", 1, 2);
            Console.WriteLine();
            return matchMode == 2;
        }

        static string ReadLineSafe(string prompt)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();
            if (line == null) return "";
            return line;
        }

        static void SearchByTextField(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count,
            string[] targetField, string query, bool startsWithOnly,
            int[] statusDictIds, string[] statusDictNames, int statusDictCount)
        {
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (MatchesText(targetField[i], query, startsWithOnly))
                {
                    if (found == 0) PrintTableHeader();
                    string statusName = GetStatusName(statusDictIds, statusDictNames, statusDictCount, statusIds[i]);
                    PrintOrderRow(ids[i], clients[i], addresses[i], orderContents[i], sums[i], couriers[i], acceptedTimes[i], deliveryTimes[i], statusName);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            else
            {
                Console.WriteLine(new string('-', 123));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void SearchAcrossAllTextFields(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count,
            string query, bool startsWithOnly,
            int[] statusDictIds, string[] statusDictNames, int statusDictCount)
        {
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string statusName = GetStatusName(statusDictIds, statusDictNames, statusDictCount, statusIds[i]);
                string matchedFields = "";
                if (MatchesText(clients[i], query, startsWithOnly)) matchedFields = AppendMatchedField(matchedFields, "Клієнт");
                if (MatchesText(addresses[i], query, startsWithOnly)) matchedFields = AppendMatchedField(matchedFields, "Адреса");
                if (MatchesText(orderContents[i], query, startsWithOnly)) matchedFields = AppendMatchedField(matchedFields, "Склад замовлення");
                if (MatchesText(couriers[i], query, startsWithOnly)) matchedFields = AppendMatchedField(matchedFields, "Кур'єр");
                if (MatchesText(statusName, query, startsWithOnly)) matchedFields = AppendMatchedField(matchedFields, "Статус");

                if (matchedFields.Length > 0)
                {
                    if (found == 0)
                    {
                        Console.WriteLine($"{"№",3} {Fit("Клієнт", 15)} {Fit("Адреса", 16)} {Fit("Склад замовлення", 20)} {"Сума",9} {Fit("Кур'єр", 14)} {Fit("Статус", 12)} {Fit("Збіг у полі", 20)}");
                        Console.WriteLine(new string('-', 116));
                    }
                    Console.WriteLine($"{ids[i],3} {Fit(clients[i], 15)} {Fit(addresses[i], 16)} {Fit(orderContents[i], 20)} {sums[i],9:F2} {Fit(couriers[i], 14)} {Fit(statusName, 12)} {Fit(matchedFields, 20)}");
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            else
            {
                Console.WriteLine(new string('-', 116));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static string AppendMatchedField(string current, string fieldName)
        {
            if (current.Length == 0) return fieldName;
            return current + ", " + fieldName;
        }

        static void SearchBySumRange(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count,
            double from, double to, int[] statusDictIds, string[] statusDictNames, int statusDictCount)
        {
            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа діапазону не може бути більшою за верхню.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (sums[i] >= from && sums[i] <= to)
                {
                    if (found == 0) PrintTableHeader();
                    string statusName = GetStatusName(statusDictIds, statusDictNames, statusDictCount, statusIds[i]);
                    PrintOrderRow(ids[i], clients[i], addresses[i], orderContents[i], sums[i], couriers[i], acceptedTimes[i], deliveryTimes[i], statusName);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"Замовлень із сумою від {from:F2} до {to:F2} грн не знайдено.");
            else
            {
                Console.WriteLine(new string('-', 123));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void EditOrder(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count,
            int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole)) return;
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            int id = ReadInt("Введіть номер замовлення для зміни: ", 1, int.MaxValue);
            int index = FindIntIndex(ids, count, id);
            if (index == -1) { Console.WriteLine($"Замовлення №{id} не знайдено."); return; }

            Console.WriteLine($"\nРедагування замовлення №{ids[index]} (порожній Enter залишає поточне значення):");

            string newClient = ReadTextField($"Клієнт [{clients[index]}]: ", 2, 40, 1, true, clients[index]);
            string newAddress = ReadTextField($"Адреса доставки [{addresses[index]}]: ", 4, 60, 2, true, addresses[index]);
            string newContent = ReadTextField($"Склад замовлення [{orderContents[index]}]: ", 3, 80, 3, true, orderContents[index]);
            double newSum = ReadDoubleField($"Сума замовлення [{sums[index]:F2}]: ", 0.01, 100000.0, true, sums[index]);
            string newCourier = ReadTextField($"Кур'єр [{couriers[index]}]: ", 2, 40, 1, true, couriers[index]);
            string newAccepted = ReadTimeField($"Час прийняття [{acceptedTimes[index]}]: ", true, acceptedTimes[index]);
            string newDelivered = ReadTimeField($"Час доставки [{deliveryTimes[index]}]: ", true, deliveryTimes[index]);

            string currentStatusName = GetStatusName(statusDictIds, statusDictNames, statusDictCount, statusIds[index]);
            int newStatus = ReadStatusIdField($"Код статусу [{statusIds[index]} - {currentStatusName}]: ", statusDictIds, statusDictNames, statusDictActive, statusDictCount, true, statusIds[index]);

            bool changed = newClient != clients[index] || newAddress != addresses[index] || newContent != orderContents[index]
                || newSum != sums[index] || newCourier != couriers[index] || newAccepted != acceptedTimes[index]
                || newDelivered != deliveryTimes[index] || newStatus != statusIds[index];

            if (!changed)
            {
                Console.WriteLine("\nЗмін не внесено.");
                return;
            }

            clients[index] = newClient;
            addresses[index] = newAddress;
            orderContents[index] = newContent;
            sums[index] = newSum;
            couriers[index] = newCourier;
            acceptedTimes[index] = newAccepted;
            deliveryTimes[index] = newDelivered;
            statusIds[index] = newStatus;
            hasUnsavedChanges = true;
            Console.WriteLine($"\nЗамовлення №{ids[index]} успішно оновлено.");
        }

        static void DeleteOrder(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds,
            ref int count, string currentRole, ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole)) return;
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            int id = ReadInt("Введіть номер замовлення для видалення: ", 1, int.MaxValue);
            int index = FindIntIndex(ids, count, id);
            if (index == -1) { Console.WriteLine($"Замовлення №{id} не знайдено."); return; }

            if (!ReadYesNo($"Справді видалити замовлення №{id} ({clients[index]})? (так/ні): "))
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                clients[i] = clients[i + 1];
                addresses[i] = addresses[i + 1];
                orderContents[i] = orderContents[i + 1];
                sums[i] = sums[i + 1];
                couriers[i] = couriers[i + 1];
                acceptedTimes[i] = acceptedTimes[i + 1];
                deliveryTimes[i] = deliveryTimes[i + 1];
                statusIds[i] = statusIds[i + 1];
            }

            count--;
            hasUnsavedChanges = true;
            Console.WriteLine($"Замовлення №{id} видалено. Лишилося записів: {count}.");
        }

        static int GetDeliveryMinutes(string acceptedTime, string deliveryTime)
        {
            string[] a = acceptedTime.Split(':');
            string[] d = deliveryTime.Split(':');
            int start = int.Parse(a[0]) * 60 + int.Parse(a[1]);
            int end = int.Parse(d[0]) * 60 + int.Parse(d[1]);
            int duration = end - start;
            if (duration < 0) duration += 24 * 60;
            return duration;
        }

        static void CalculateSummary(
            int[] ids, double[] sums, string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int count,
            out double totalSum, out double averageSum, out double minSum, out int minId, out double maxSum, out int maxId,
            out double averageDeliveryMinutes, out string[] uniqueCouriers, out double[] courierAvgMinutes, out int uniqueCourierCount)
        {
            if (count <= 0)
            {
                totalSum = 0; averageSum = 0; minSum = 0; minId = 0; maxSum = 0; maxId = 0;
                averageDeliveryMinutes = 0;
                uniqueCouriers = new string[0];
                courierAvgMinutes = new double[0];
                uniqueCourierCount = 0;
                return;
            }

            totalSum = 0;
            minSum = sums[0]; minId = ids[0];
            maxSum = sums[0]; maxId = ids[0];
            int totalDeliveryMinutes = 0;

            uniqueCouriers = new string[count];
            int[] courierMinutes = new int[count];
            int[] courierOrderCounts = new int[count];
            uniqueCourierCount = 0;

            for (int i = 0; i < count; i++)
            {
                totalSum += sums[i];
                if (sums[i] < minSum) { minSum = sums[i]; minId = ids[i]; }
                if (sums[i] > maxSum) { maxSum = sums[i]; maxId = ids[i]; }

                int duration = GetDeliveryMinutes(acceptedTimes[i], deliveryTimes[i]);
                totalDeliveryMinutes += duration;

                int courierIndex = FindTextIndex(uniqueCouriers, uniqueCourierCount, couriers[i]);
                if (courierIndex == -1)
                {
                    uniqueCouriers[uniqueCourierCount] = couriers[i];
                    courierMinutes[uniqueCourierCount] = duration;
                    courierOrderCounts[uniqueCourierCount] = 1;
                    uniqueCourierCount++;
                }
                else
                {
                    courierMinutes[courierIndex] += duration;
                    courierOrderCounts[courierIndex]++;
                }
            }

            averageSum = totalSum / count;
            averageDeliveryMinutes = (double)totalDeliveryMinutes / count;
            courierAvgMinutes = new double[uniqueCourierCount];
            for (int i = 0; i < uniqueCourierCount; i++)
            {
                courierAvgMinutes[i] = (double)courierMinutes[i] / courierOrderCounts[i];
            }
        }

        static void ShowSummary(int[] ids, double[] sums, string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculateSummary(
                ids, sums, couriers, acceptedTimes, deliveryTimes, count,
                out double totalSum, out double averageSum, out double minSum, out int minId, out double maxSum, out int maxId,
                out double averageDeliveryMinutes, out string[] uniqueCouriers, out double[] courierAvgMinutes, out int uniqueCourierCount);

            Console.WriteLine("=== Підсумки за замовленнями ===");
            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Загальна сума замовлень: {totalSum:F2} грн");
            Console.WriteLine($"Середня сума замовлення: {averageSum:F2} грн");
            Console.WriteLine($"Найменше замовлення: №{minId} на суму {minSum:F2} грн");
            Console.WriteLine($"Найбільше замовлення: №{maxId} на суму {maxSum:F2} грн");
            Console.WriteLine($"Загальний середній час доставки: {averageDeliveryMinutes:F1} хв");
            Console.WriteLine("Середній час доставки по кожному кур'єру:");
            for (int i = 0; i < uniqueCourierCount; i++)
            {
                Console.WriteLine($"- {uniqueCouriers[i]}: {courierAvgMinutes[i]:F1} хв");
            }
        }

        static void PrintAllOrders(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds, int count,
            int[] statusDictIds, string[] statusDictNames, int statusDictCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                string statusName = GetStatusName(statusDictIds, statusDictNames, statusDictCount, statusIds[i]);
                PrintOrderRow(ids[i], clients[i], addresses[i], orderContents[i], sums[i], couriers[i], acceptedTimes[i], deliveryTimes[i], statusName);
            }

            Console.WriteLine(new string('-', 123));
            Console.WriteLine($"Записів: {count}.");

            CalculateSummary(
                ids, sums, couriers, acceptedTimes, deliveryTimes, count,
                out double totalSum, out double averageSum, out double minSum, out int minId, out double maxSum, out int maxId,
                out double overallAverage, out string[] uniqueCouriers, out double[] courierAvgMinutes, out int uniqueCourierCount);

            Console.WriteLine($"Загальний середній час доставки: {overallAverage:F1} хв.");
            Console.WriteLine("Середній час доставки по кур'єрах:");
            for (int i = 0; i < uniqueCourierCount; i++)
            {
                Console.WriteLine($"- {uniqueCouriers[i]}: {courierAvgMinutes[i]:F1} хв");
            }
        }

        static void SeedSampleOrders(
            int[] ids, string[] clients, string[] addresses, string[] orderContents, double[] sums,
            string[] couriers, string[] acceptedTimes, string[] deliveryTimes, int[] statusIds,
            ref int count, ref int nextId, int capacity,
            int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive,
            ref int statusDictCount, ref int nextStatusDictId, int statusCapacity,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole)) return;

            bool addedStatuses = false;
            if (statusDictCount == 0)
            {
                string[] defaultStatuses = { "Нове", "Готується", "У дорозі", "Доставлено", "Скасовано" };
                for (int i = 0; i < defaultStatuses.Length && statusDictCount < statusCapacity; i++)
                {
                    statusDictIds[statusDictCount] = nextStatusDictId;
                    statusDictNames[statusDictCount] = defaultStatuses[i];
                    statusDictActive[statusDictCount] = true;
                    statusDictCount++;
                    nextStatusDictId++;
                    addedStatuses = true;
                }
            }

            int fallbackStatusId = GetFallbackStatusId(statusDictIds, statusDictActive, statusDictCount);
            if (fallbackStatusId == -1)
            {
                Console.WriteLine("Не вдалося додати тестові записи: довідник статусів порожній.");
                return;
            }

            string[] sampleClients = { "Ковальчук Олена", "Мельник Тарас", "Бондаренко Сергій", "Ткаченко Ірина", "Шевченко Микола", "Кравчук Андрій" };
            string[] sampleAddresses = { "вул. Корзо, 12", "пл. Петефі, 24", "вул. Минайська, 8", "вул. Митна, 19", "пр. Свободи, 31", "вул. Довженка, 11" };
            string[] sampleContents = { "Піца Маргарита, кола", "Бургер меню, картопля", "Суші сет Філадельфія великий з соусом та імбирем", "Борщ, вареники, узвар", "Паста Карбонара, сік", "Шаурма фірмова, айран" };
            double[] sampleSums = { 340.00, 285.50, 620.00, 245.00, 310.00, 195.00 };
            string[] sampleCouriers = { "Петренко Іван", "Сидоренко Олег", "Петренко Іван", "Гнатюк Максим", "Сидоренко Олег", "Гнатюк Максим" };
            string[] sampleAccepted = { "12:10", "12:25", "13:00", "13:15", "14:05", "14:40" };
            string[] sampleDelivered = { "12:42", "13:05", "13:38", "13:45", "14:55", "15:06" };
            int[] sampleStatuses = { 4, 4, 4, 3, 4, 3 };

            int added = 0;
            for (int i = 0; i < sampleClients.Length; i++)
            {
                if (count == capacity) break;

                int chosenStatusId = sampleStatuses[i];
                if (FindIntIndex(statusDictIds, statusDictCount, chosenStatusId) == -1)
                {
                    chosenStatusId = fallbackStatusId;
                }

                ids[count] = nextId;
                clients[count] = Normalize(sampleClients[i]);
                addresses[count] = Normalize(sampleAddresses[i]);
                orderContents[count] = Normalize(sampleContents[i]);
                sums[count] = sampleSums[i];
                couriers[count] = Normalize(sampleCouriers[i]);
                acceptedTimes[count] = sampleAccepted[i];
                deliveryTimes[count] = sampleDelivered[i];
                statusIds[count] = chosenStatusId;
                count++;
                nextId++;
                added++;
            }

            if (addedStatuses || added > 0) hasUnsavedChanges = true;
            if (added == 0) Console.WriteLine("Сховище вже заповнене.");
            else Console.WriteLine($"Додано {added} тестових записів.");
        }
    }
}