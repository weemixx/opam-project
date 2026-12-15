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

                                int reloadedIndex = FindUserIndexByLogin(logins, userCount, currentLogin);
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
                        CsvMenu(
                            ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds,
                            ref count, ref nextId, Capacity,
                            statusDictIds, statusDictCount,
                            currentRole, ref hasUnsavedChanges);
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
            if (value == null)
            {
                return "";
            }

            bool needQuotes = value.Contains(Separator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");

            if (!needQuotes)
            {
                return value;
            }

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
                        if (fieldCount < buffer.Length)
                        {
                            buffer[fieldCount] = current;
                        }
                        fieldCount++;
                        current = "";
                    }
                    else
                    {
                        current += c;
                    }
                }
            }

            if (inQuotes)
            {
                hasUnclosedQuote = true;
            }

            if (fieldCount < buffer.Length)
            {
                buffer[fieldCount] = current;
            }
            fieldCount++;

            int resultLength = fieldCount < buffer.Length ? fieldCount : buffer.Length;
            string[] result = new string[resultLength];
            for (int i = 0; i < resultLength; i++)
            {
                result[i] = buffer[i];
            }

            return result;
        }

        static bool IsValidCsvTime(string value)
        {
            return DateTime.TryParseExact(
                value,
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _);
        }

        static string ReadCsvPath(string prompt, string defaultFileName)
        {
            Console.Write(prompt);
            string fileName = Normalize(Console.ReadLine());
            if (fileName.Length == 0)
            {
                fileName = defaultFileName;
            }

            return PathTo(fileName);
        }

        static void CsvMenu(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            ref int count,
            ref int nextId,
            int capacity,
            int[] statusDictIds,
            int statusDictCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return;
            }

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
                ImportCsv(
                    ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds,
                    ref count, ref nextId, capacity,
                    statusDictIds, statusDictCount,
                    ref hasUnsavedChanges);
            }
        }

        static void ExportCsv(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count)
        {
            string path = ReadCsvPath("Ім'я файлу для експорту (Enter для records.csv): ", "records.csv");
            string[] lines = new string[count + 1];

            lines[0] = string.Join(
                Separator,
                "Номер",
                "Клієнт",
                "Адреса",
                "Склад замовлення",
                "Сума",
                "Кур'єр",
                "Час прийняття",
                "Час доставки",
                "Статус");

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
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel.");
            }
        }

        static void ImportCsv(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            ref int count,
            ref int nextId,
            int capacity,
            int[] statusDictIds,
            int statusDictCount,
            ref bool hasUnsavedChanges)
        {
            Console.WriteLine("Оберіть режим імпорту:");
            Console.WriteLine("1 - додати до існуючих записів");
            Console.WriteLine("2 - замінити існуючі записи");
            int mode = ReadInt("Ваш вибір (1-2): ", 1, 2);
            bool appendMode = (mode == 1);
            Console.WriteLine();

            if (!appendMode && count > 0)
            {
                bool confirmed = ReadYesNo($"У сховищі вже є {count} записів. Замінити їх даними з CSV? (так/ні): ");
                if (!confirmed)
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
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                string[] parts = SplitCsvLine(lines[i], Separator[0], out bool hasUnclosedQuote);

                if (!headerChecked)
                {
                    headerChecked = true;
                    if (!hasUnclosedQuote && parts.Length > 0 && !int.TryParse(parts[0].Trim(), out _))
                    {
                        continue;
                    }
                }

                readCount++;
                int lineNumber = i + 1;

                if (hasUnclosedQuote)
                {
                    errors[errorCount] = $"рядок {lineNumber}: незакриті лапки";
                    errorCount++;
                    continue;
                }

                if (parts.Length != 9)
                {
                    errors[errorCount] = $"рядок {lineNumber}: полів {parts.Length} замість 9";
                    errorCount++;
                    continue;
                }

                string idText = parts[0].Trim();
                if (!int.TryParse(idText, out int id))
                {
                    errors[errorCount] = $"рядок {lineNumber}: «{idText}» не є числом";
                    errorCount++;
                    continue;
                }

                if (id <= 0)
                {
                    errors[errorCount] = $"рядок {lineNumber}: номер замовлення має бути додатним";
                    errorCount++;
                    continue;
                }

                bool duplicateInTemp = FindIndexById(tempIds, acceptedCount, id) != -1;
                bool duplicateInStorage = appendMode && FindIndexById(ids, count, id) != -1;
                if (duplicateInTemp || duplicateInStorage)
                {
                    errors[errorCount] = $"рядок {lineNumber}: дубльований номер замовлення {id}";
                    errorCount++;
                    continue;
                }

                string client = Normalize(parts[1]);
                if (client.Length == 0)
                {
                    errors[errorCount] = $"рядок {lineNumber}: порожнє поле клієнта";
                    errorCount++;
                    continue;
                }

                string address = Normalize(parts[2]);
                if (address.Length == 0)
                {
                    errors[errorCount] = $"рядок {lineNumber}: порожня адреса доставки";
                    errorCount++;
                    continue;
                }

                string content = Normalize(parts[3]);
                if (content.Length == 0)
                {
                    errors[errorCount] = $"рядок {lineNumber}: порожній склад замовлення";
                    errorCount++;
                    continue;
                }

                string sumText = parts[4].Trim();
                if (!double.TryParse(sumText, NumberStyles.Float, CultureInfo.InvariantCulture, out double sum))
                {
                    errors[errorCount] = $"рядок {lineNumber}: сума «{sumText}» не є числом";
                    errorCount++;
                    continue;
                }

                if (sum <= 0)
                {
                    errors[errorCount] = $"рядок {lineNumber}: сума має бути більшою за 0";
                    errorCount++;
                    continue;
                }

                string courier = Normalize(parts[5]);
                if (courier.Length == 0)
                {
                    errors[errorCount] = $"рядок {lineNumber}: порожнє поле кур'єра";
                    errorCount++;
                    continue;
                }

                string acceptedTime = Normalize(parts[6]);
                if (!IsValidCsvTime(acceptedTime))
                {
                    errors[errorCount] = $"рядок {lineNumber}: час прийняття «{acceptedTime}» не є коректним (ГГ:ХХ)";
                    errorCount++;
                    continue;
                }

                string deliveryTime = Normalize(parts[7]);
                if (!IsValidCsvTime(deliveryTime))
                {
                    errors[errorCount] = $"рядок {lineNumber}: час доставки «{deliveryTime}» не є коректним (ГГ:ХХ)";
                    errorCount++;
                    continue;
                }

                string statusText = parts[8].Trim();
                if (!int.TryParse(statusText, out int statusId))
                {
                    errors[errorCount] = $"рядок {lineNumber}: код статусу «{statusText}» не є числом";
                    errorCount++;
                    continue;
                }

                if (FindStatusIndexById(statusDictIds, statusDictCount, statusId) == -1)
                {
                    errors[errorCount] = $"рядок {lineNumber}: статус із кодом {statusId} не знайдено в довіднику";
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

                if (id > maxId)
                {
                    maxId = id;
                }

                acceptedCount++;
            }

            if (acceptedCount > 0)
            {
                if (appendMode)
                {
                    for (int i = 0; i < acceptedCount; i++)
                    {
                        ids[count + i] = tempIds[i];
                        clients[count + i] = tempClients[i];
                        addresses[count + i] = tempAddresses[i];
                        orderContents[count + i] = tempContents[i];
                        sums[count + i] = tempSums[i];
                        couriers[count + i] = tempCouriers[i];
                        acceptedTimes[count + i] = tempAccepted[i];
                        deliveryTimes[count + i] = tempDelivered[i];
                        statusIds[count + i] = tempStatuses[i];
                    }

                    count += acceptedCount;
                    if (maxId >= nextId)
                    {
                        nextId = maxId + 1;
                    }
                }
                else
                {
                    for (int i = 0; i < acceptedCount; i++)
                    {
                        ids[i] = tempIds[i];
                        clients[i] = tempClients[i];
                        addresses[i] = tempAddresses[i];
                        orderContents[i] = tempContents[i];
                        sums[i] = tempSums[i];
                        couriers[i] = tempCouriers[i];
                        acceptedTimes[i] = tempAccepted[i];
                        deliveryTimes[i] = tempDelivered[i];
                        statusIds[i] = tempStatuses[i];
                    }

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

            if (overflowCount > 0)
            {
                Console.WriteLine($"Не вмістилося через переповнення сховища (місткість {capacity}): {overflowCount}");
            }

            for (int i = 0; i < errorCount; i++)
            {
                Console.WriteLine($"  {errors[i]}");
            }

            if (!appendMode && acceptedCount == 0)
            {
                Console.WriteLine("Жодного коректного запису не знайдено — попередні дані залишено без змін.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = Normalize(Console.ReadLine()).ToLower();

                if (answer == "так")
                {
                    return true;
                }

                if (answer == "ні")
                {
                    return false;
                }

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static bool ConfirmExit(
            ref bool hasUnsavedChanges,
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            int userCount,
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            int statusDictCount,
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count)
        {
            if (!hasUnsavedChanges)
            {
                return true;
            }

            bool shouldSave = ReadYesNo("Є незбережені зміни. Зберегти дані перед виходом? (так/ні): ");
            if (!shouldSave)
            {
                return true;
            }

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

        static bool IsValidTimeFormat(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            string[] parts = value.Split(':');
            if (parts.Length != 2)
            {
                return false;
            }

            if (!int.TryParse(parts[0], out int hours) || !int.TryParse(parts[1], out int minutes))
            {
                return false;
            }

            return hours >= 0 && hours <= 23 && minutes >= 0 && minutes <= 59;
        }

        static string UserToLine(
            int userId,
            string login,
            int passwordHash,
            string fullName,
            string role,
            bool isActive)
        {
            return userId + ";"
                + login + ";"
                + passwordHash + ";"
                + fullName + ";"
                + role + ";"
                + isActive;
        }

        static string CategoryToLine(int id, string name, bool isActive)
        {
            return id + ";" + name + ";" + isActive;
        }

        static string RecordToLine(
            int id,
            string client,
            string address,
            string content,
            double sum,
            string courier,
            string acceptedTime,
            string deliveryTime,
            int statusId)
        {
            return id + ";"
                + Escape(client) + ";"
                + Escape(address) + ";"
                + Escape(content) + ";"
                + sum.ToString(CultureInfo.InvariantCulture) + ";"
                + Escape(courier) + ";"
                + Escape(acceptedTime) + ";"
                + Escape(deliveryTime) + ";"
                + statusId;
        }

        static bool SaveAllData(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            int userCount,
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            int statusDictCount,
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count)
        {
            bool usersSaved = SaveUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
            bool categoriesSaved = SaveCategories(statusDictIds, statusDictNames, statusDictActive, statusDictCount);
            bool recordsSaved = SaveRecords(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count);

            return usersSaved && categoriesSaved && recordsSaved;
        }

        static void LoadAllData(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            int userCapacity,
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            ref int statusDictCount,
            ref int nextStatusDictId,
            int statusCapacity,
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            ref int count,
            ref int nextId,
            int capacity)
        {
            LoadUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, userCapacity);
            LoadCategories(statusDictIds, statusDictNames, statusDictActive, ref statusDictCount, ref nextStatusDictId, statusCapacity);
            LoadRecords(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, ref count, ref nextId, capacity, statusDictIds, statusDictCount);
        }

        static bool SaveUsers(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            int userCount)
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];

            for (int i = 0; i < userCount; i++)
            {
                lines[i] = UserToLine(userIds[i], logins[i], passwordHashes[i], fullNames[i], roles[i], userActive[i]);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount} ({path}).");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
                return false;
            }
        }

        static void LoadUsers(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            int userCapacity)
        {
            string path = PathTo("users.txt");

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл користувачів не знайдено, починаємо з початкового списку користувачів.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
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
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (userCount == userCapacity)
                {
                    overflow = true;
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6)
                {
                    skipped++;
                    continue;
                }

                bool okId = int.TryParse(parts[0].Trim(), out int id) && id > 0;
                string login = Normalize(parts[1]);
                bool okHash = int.TryParse(parts[2].Trim(), out int hash);
                string fullName = Normalize(parts[3]);
                string role = Normalize(parts[4]);
                bool okActive = bool.TryParse(parts[5].Trim(), out bool active);

                bool okRole = (role == "адміністратор" || role == "користувач");

                if (!okId
                    || login.Length < 3
                    || login.Contains(" ")
                    || !okHash
                    || fullName.Length == 0
                    || !okRole
                    || !okActive)
                {
                    skipped++;
                    continue;
                }

                if (FindUserIndexById(userIds, userCount, id) != -1
                    || FindUserIndexByLogin(logins, userCount, login) != -1)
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

                if (id > maxId)
                {
                    maxId = id;
                }

                userCount++;
            }

            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount}.");

            if (skipped > 0)
            {
                Console.WriteLine($"Пропущено пошкоджених рядків у users.txt: {skipped}.");
            }

            if (overflow)
            {
                Console.WriteLine($"Увага: досягнуто максимальної місткості користувачів ({userCapacity}), решту рядків не завантажено.");
            }
        }

        static bool SaveCategories(
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            int statusDictCount)
        {
            string path = PathTo("categories.txt");
            string[] lines = new string[statusDictCount];

            for (int i = 0; i < statusDictCount; i++)
            {
                lines[i] = CategoryToLine(statusDictIds[i], statusDictNames[i], statusDictActive[i]);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено статусів довідника: {statusDictCount} ({path}).");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти довідник статусів: {e.Message}");
                return false;
            }
        }

        static void LoadCategories(
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            ref int statusDictCount,
            ref int nextStatusDictId,
            int statusCapacity)
        {
            string path = PathTo("categories.txt");

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл довідника статусів не знайдено, починаємо з порожнього довідника.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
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
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (statusDictCount == statusCapacity)
                {
                    overflow = true;
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    skipped++;
                    continue;
                }

                bool okId = int.TryParse(parts[0].Trim(), out int id) && id > 0;
                string name = Normalize(parts[1]);
                bool okActive = bool.TryParse(parts[2].Trim(), out bool active);

                if (!okId || name.Length < 2 || !okActive)
                {
                    skipped++;
                    continue;
                }

                if (FindStatusIndexById(statusDictIds, statusDictCount, id) != -1
                    || FindStatusIndexByName(statusDictNames, statusDictCount, name) != -1)
                {
                    skipped++;
                    continue;
                }

                statusDictIds[statusDictCount] = id;
                statusDictNames[statusDictCount] = name;
                statusDictActive[statusDictCount] = active;

                if (id > maxId)
                {
                    maxId = id;
                }

                statusDictCount++;
            }

            nextStatusDictId = maxId + 1;
            Console.WriteLine($"Завантажено статусів довідника: {statusDictCount}.");

            if (skipped > 0)
            {
                Console.WriteLine($"Пропущено пошкоджених рядків у categories.txt: {skipped}.");
            }

            if (overflow)
            {
                Console.WriteLine($"Увага: досягнуто максимальної місткості довідника ({statusCapacity}), решту рядків не завантажено.");
            }
        }

        static bool SaveRecords(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count)
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                lines[i] = RecordToLine(
                    ids[i],
                    clients[i],
                    addresses[i],
                    orderContents[i],
                    sums[i],
                    couriers[i],
                    acceptedTimes[i],
                    deliveryTimes[i],
                    statusIds[i]);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено замовлень: {count} ({path}).");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти замовлення: {e.Message}");
                return false;
            }
        }

        static void LoadRecords(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            ref int count,
            ref int nextId,
            int capacity,
            int[] statusDictIds,
            int statusDictCount)
        {
            string path = PathTo("records.txt");

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл даних замовлень не знайдено, починаємо з порожнього сховища.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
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
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (count == capacity)
                {
                    overflow = true;
                    break;
                }

                string[] parts = SplitCsvLine(lines[i], ';', out bool hasUnclosedQuote);
                if (hasUnclosedQuote || parts.Length != 9)
                {
                    skipped++;
                    continue;
                }

                bool okId = int.TryParse(parts[0].Trim(), out int id) && id > 0;
                string client = Normalize(parts[1]);
                string address = Normalize(parts[2]);
                string content = Normalize(parts[3]);
                bool okSum = double.TryParse(parts[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double sum) && sum > 0;
                string courier = Normalize(parts[5]);
                string acceptedTime = Normalize(parts[6]);
                string deliveryTime = Normalize(parts[7]);
                bool okStatusId = int.TryParse(parts[8].Trim(), out int statusId) && statusId > 0;
                bool statusExists = okStatusId && FindStatusIndexById(statusDictIds, statusDictCount, statusId) != -1;

                if (!okId
                    || client.Length == 0
                    || address.Length == 0
                    || content.Length == 0
                    || !okSum
                    || courier.Length == 0
                    || !IsValidTimeFormat(acceptedTime)
                    || !IsValidTimeFormat(deliveryTime)
                    || !statusExists)
                {
                    skipped++;
                    continue;
                }

                if (FindIndexById(ids, count, id) != -1)
                {
                    skipped++;
                    continue;
                }

                ids[count] = id;
                clients[count] = client;
                addresses[count] = address;
                orderContents[count] = content;
                sums[count] = sum;
                couriers[count] = courier;
                acceptedTimes[count] = acceptedTime;
                deliveryTimes[count] = deliveryTime;
                statusIds[count] = statusId;

                if (id > maxId)
                {
                    maxId = id;
                }

                count++;
            }

            nextId = maxId + 1;
            Console.WriteLine($"Завантажено замовлень: {count}.");

            if (skipped > 0)
            {
                Console.WriteLine($"Пропущено пошкоджених рядків у records.txt: {skipped}.");
            }

            if (overflow)
            {
                Console.WriteLine($"Увага: досягнуто максимальної місткості сховища ({capacity}), решту рядків не завантажено.");
            }
        }

        static int FindUserIndexById(int[] userIds, int userCount, int id)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (userIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static int FindUserIndexByLogin(string[] logins, int userCount, string login)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    return i;
                }
            }
            return -1;
        }

        static int FindStatusIndexByName(string[] statusDictNames, int statusDictCount, string name)
        {
            for (int i = 0; i < statusDictCount; i++)
            {
                if (statusDictNames[i].ToLower() == name.ToLower())
                {
                    return i;
                }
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
            if (hasUnsavedChanges)
            {
                Console.WriteLine("Увага: є незбережені зміни.");
            }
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

            if (IsAdmin(role))
            {
                Console.WriteLine("2 - додати замовлення");
            }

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
            Console.Clear();
        }

        static void EnsureDefaultAdmin(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            int userCapacity)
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

        static bool RegisterUser(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            int userCapacity)
        {
            if (userCount == userCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadLogin("Логін (3-20 символів, без пробілів): ", 3, 20);

            if (FindUserIndexByLogin(logins, userCount, login) != -1)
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

            string fullName = ReadNameText("Прізвище та ім'я: ", 2, 40);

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

        static int LoginUser(
            string[] logins,
            int[] passwordHashes,
            bool[] userActive,
            int userCount)
        {
            string login = ReadText("Логін: ", 1, 20);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower()
                    && passwordHashes[i] == hash
                    && userActive[i])
                {
                    return i;
                }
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
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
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

                if (char.IsControl(key.KeyChar))
                {
                    continue;
                }

                password += key.KeyChar;
                Console.Write("*");
            }
        }

        static void RunEncodingExperiment()
        {
            Console.Write("Введіть рядок для дослідження кодів символів: ");
            string text = Console.ReadLine() ?? "";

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

            int totalBytes = Encoding.UTF8.GetByteCount(text);

            Console.WriteLine(new string('-', 44));
            Console.WriteLine($"Кількість символів (text.Length): {text.Length}");
            Console.WriteLine($"Кількість кодових позицій Unicode: {codePointCount}");
            Console.WriteLine($"Підсумковий розмір у UTF-8 (байтів): {totalBytes}");
        }

        static string Normalize(string input)
        {
            if (input == null)
            {
                return "";
            }

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }

            return result;
        }

        static string Fit(string value, int width)
        {
            if (value == null)
            {
                value = "";
            }

            if (width <= 1)
            {
                return value.Length > 0 ? "…" : "";
            }

            if (value.Length <= width)
            {
                return value.PadRight(width);
            }

            return value.Substring(0, width - 1) + "…";
        }

        static bool LooksLikeName(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'' && c != '’')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static bool LooksLikeAddress(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (!char.IsDigit(c) && c != ' ' && c != '.' && c != ',' && c != '-' && c != '/' && c != '№' && c != '\'' && c != '’')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static bool LooksLikeOrderContent(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (!char.IsDigit(c) && c != ' ' && c != ',' && c != '.' && c != '-' && c != '(' && c != ')' && c != '+' && c != '/' && c != '\'' && c != '’' && c != '%' && c != ';' && c != '"')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static bool MatchesText(string source, string query, bool startsWithOnly)
        {
            if (source == null || query == null)
            {
                return false;
            }

            if (startsWithOnly)
            {
                return source.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }

            return source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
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

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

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

        static string ReadText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: довжина має бути не менше {minLength} символів.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: довжина має бути не більше {maxLength} символів.");
                    continue;
                }

                return value;
            }
        }

        static string ReadNameText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength, maxLength);
                if (!LooksLikeName(value))
                {
                    Console.WriteLine("Помилка: дозволені лише літери (щонайменше дві), пробіли, дефіси та апострофи.");
                    continue;
                }

                return value;
            }
        }

        static string ReadAddressText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength, maxLength);
                if (!LooksLikeAddress(value))
                {
                    Console.WriteLine("Помилка: адреса має містити щонайменше дві літери та лише дозволені символи (літери, цифри, пробіл, . , - / № ').");
                    continue;
                }

                return value;
            }
        }

        static string ReadContentText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength, maxLength);
                if (!LooksLikeOrderContent(value))
                {
                    Console.WriteLine("Помилка: склад замовлення має містити щонайменше дві літери без заборонених символів.");
                    continue;
                }

                return value;
            }
        }

        static string ReadTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

                if (input.Length == 0)
                {
                    Console.WriteLine("Помилка: введіть час у форматі ГГ:ХХ.");
                    continue;
                }

                string[] parts = input.Split(':');
                if (parts.Length != 2)
                {
                    Console.WriteLine("Помилка: використовуйте двокрапку, наприклад 14:30.");
                    continue;
                }

                if (!int.TryParse(parts[0], out int hours) || !int.TryParse(parts[1], out int minutes))
                {
                    Console.WriteLine("Помилка: години та хвилини мають бути цілими числами.");
                    continue;
                }

                if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59)
                {
                    Console.WriteLine("Помилка: години мають бути від 0 до 23, хвилини — від 0 до 59.");
                    continue;
                }

                return $"{hours:D2}:{minutes:D2}";
            }
        }

        static string ReadOptionalNameText(string prompt, string currentValue, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string trimmed = Normalize(Console.ReadLine());

                if (trimmed.Length == 0)
                {
                    return currentValue;
                }

                if (trimmed.Length < minLength || trimmed.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: довжина має бути від {minLength} до {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeName(trimmed))
                {
                    Console.WriteLine("Помилка: дозволені лише літери (щонайменше дві), пробіли, дефіси та апострофи.");
                    continue;
                }

                return trimmed;
            }
        }

        static string ReadOptionalAddressText(string prompt, string currentValue, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string trimmed = Normalize(Console.ReadLine());

                if (trimmed.Length == 0)
                {
                    return currentValue;
                }

                if (trimmed.Length < minLength || trimmed.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: довжина має бути від {minLength} до {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeAddress(trimmed))
                {
                    Console.WriteLine("Помилка: адреса має містити щонайменше дві літери та лише дозволені символи.");
                    continue;
                }

                return trimmed;
            }
        }

        static string ReadOptionalContentText(string prompt, string currentValue, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string trimmed = Normalize(Console.ReadLine());

                if (trimmed.Length == 0)
                {
                    return currentValue;
                }

                if (trimmed.Length < minLength || trimmed.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: довжина має бути від {minLength} до {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeOrderContent(trimmed))
                {
                    Console.WriteLine("Помилка: склад замовлення має містити щонайменше дві літери без заборонених символів.");
                    continue;
                }

                return trimmed;
            }
        }

        static double ReadOptionalDouble(string prompt, double currentValue, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string trimmed = Normalize(Console.ReadLine());

                if (trimmed.Length == 0)
                {
                    return currentValue;
                }

                if (!double.TryParse(trimmed, out double value))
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

        static string ReadOptionalTime(string prompt, string currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string trimmed = Normalize(Console.ReadLine());

                if (trimmed.Length == 0)
                {
                    return currentValue;
                }

                string[] parts = trimmed.Split(':');
                if (parts.Length != 2)
                {
                    Console.WriteLine("Помилка: використовуйте двокрапку, наприклад 14:30.");
                    continue;
                }

                if (!int.TryParse(parts[0], out int hours) || !int.TryParse(parts[1], out int minutes))
                {
                    Console.WriteLine("Помилка: години та хвилини мають бути цілими числами.");
                    continue;
                }

                if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59)
                {
                    Console.WriteLine("Помилка: години мають бути від 0 до 23, хвилини — від 0 до 59.");
                    continue;
                }

                return $"{hours:D2}:{minutes:D2}";
            }
        }

        static int FindStatusIndexById(int[] statusDictIds, int statusDictCount, int id)
        {
            for (int i = 0; i < statusDictCount; i++)
            {
                if (statusDictIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static string GetStatusName(int[] statusDictIds, string[] statusDictNames, int statusDictCount, int id)
        {
            int index = FindStatusIndexById(statusDictIds, statusDictCount, id);
            if (index >= 0)
            {
                return statusDictNames[index];
            }
            return "(невідомий)";
        }

        static bool HasActiveStatuses(bool[] statusDictActive, int statusDictCount)
        {
            for (int i = 0; i < statusDictCount; i++)
            {
                if (statusDictActive[i])
                {
                    return true;
                }
            }
            return false;
        }

        static void PrintActiveStatuses(int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount)
        {
            Console.WriteLine("Доступні активні статуси:");
            for (int i = 0; i < statusDictCount; i++)
            {
                if (statusDictActive[i])
                {
                    Console.WriteLine($"  {statusDictIds[i]} - {statusDictNames[i]}");
                }
            }
        }

        static int ReadActiveStatusId(int[] statusDictIds, string[] statusDictNames, bool[] statusDictActive, int statusDictCount)
        {
            PrintActiveStatuses(statusDictIds, statusDictNames, statusDictActive, statusDictCount);

            while (true)
            {
                int chosenId = ReadInt("Оберіть код статусу: ", 1, int.MaxValue);
                int index = FindStatusIndexById(statusDictIds, statusDictCount, chosenId);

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

        static int ReadOptionalActiveStatusId(
            string prompt,
            int currentValue,
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            int statusDictCount)
        {
            if (HasActiveStatuses(statusDictActive, statusDictCount))
            {
                PrintActiveStatuses(statusDictIds, statusDictNames, statusDictActive, statusDictCount);
            }

            while (true)
            {
                Console.Write(prompt);
                string trimmed = Normalize(Console.ReadLine());

                if (trimmed.Length == 0)
                {
                    return currentValue;
                }

                if (!int.TryParse(trimmed, out int chosenId))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }

                int index = FindStatusIndexById(statusDictIds, statusDictCount, chosenId);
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

        static void ManageStatusesMenu(
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            ref int statusDictCount,
            ref int nextStatusDictId,
            int statusCapacity,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Довідник статусів ===");
            Console.WriteLine("1 - показати всі статуси");
            Console.WriteLine("2 - додати статус");
            Console.WriteLine("3 - вимкнути статус");
            Console.WriteLine("0 - назад");
            int action = ReadInt("Ваш вибір (0-3): ", 0, 3);
            Console.WriteLine();

            if (action == 1)
            {
                PrintAllStatuses(statusDictIds, statusDictNames, statusDictActive, statusDictCount);
            }
            else if (action == 2)
            {
                AddStatus(statusDictIds, statusDictNames, statusDictActive, ref statusDictCount, ref nextStatusDictId, statusCapacity, ref hasUnsavedChanges);
            }
            else if (action == 3)
            {
                DisableStatus(statusDictIds, statusDictNames, statusDictActive, statusDictCount, ref hasUnsavedChanges);
            }
        }

        static void PrintAllStatuses(
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            int statusDictCount)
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

        static void AddStatus(
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            ref int statusDictCount,
            ref int nextStatusDictId,
            int statusCapacity,
            ref bool hasUnsavedChanges)
        {
            if (statusDictCount == statusCapacity)
            {
                Console.WriteLine("Довідник статусів заповнений.");
                return;
            }

            string name = ReadNameText("Назва статусу: ", 2, 30);

            if (FindStatusIndexByName(statusDictNames, statusDictCount, name) != -1)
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

        static void DisableStatus(
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            int statusDictCount,
            ref bool hasUnsavedChanges)
        {
            if (statusDictCount == 0)
            {
                Console.WriteLine("Довідник статусів порожній.");
                return;
            }

            PrintAllStatuses(statusDictIds, statusDictNames, statusDictActive, statusDictCount);
            Console.WriteLine();

            int id = ReadInt("Введіть код статусу для вимкнення: ", 1, int.MaxValue);
            int index = FindStatusIndexById(statusDictIds, statusDictCount, id);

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

        static void ShowPivotTable(
            int[] statusIds,
            string[] couriers,
            double[] sums,
            int count,
            int[] statusDictIds,
            string[] statusDictNames,
            int statusDictCount)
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
            int mode = ReadInt("Ваш вибір (1-2): ", 1, 2);
            bool sumMode = (mode == 2);
            Console.WriteLine();

            string[] uniqueCouriers = new string[count];
            int uniqueCourierCount = 0;

            for (int i = 0; i < count; i++)
            {
                int courierIndex = FindCourierIndex(uniqueCouriers, uniqueCourierCount, couriers[i]);
                if (courierIndex == -1)
                {
                    uniqueCouriers[uniqueCourierCount] = couriers[i];
                    uniqueCourierCount++;
                }
            }

            double[,] grid = BuildPivotGrid(
                statusIds,
                couriers,
                sums,
                count,
                statusDictIds,
                statusDictCount,
                uniqueCouriers,
                uniqueCourierCount,
                sumMode);

            PrintPivotTable(grid, statusDictNames, statusDictCount, uniqueCouriers, uniqueCourierCount, sumMode);
        }

        static int FindCourierIndex(string[] uniqueCouriers, int uniqueCourierCount, string courier)
        {
            for (int i = 0; i < uniqueCourierCount; i++)
            {
                if (uniqueCouriers[i] == courier)
                {
                    return i;
                }
            }
            return -1;
        }

        static double[,] BuildPivotGrid(
            int[] statusIds,
            string[] couriers,
            double[] sums,
            int count,
            int[] statusDictIds,
            int statusDictCount,
            string[] uniqueCouriers,
            int uniqueCourierCount,
            bool sumMode)
        {
            double[,] grid = new double[statusDictCount, uniqueCourierCount];

            for (int k = 0; k < count; k++)
            {
                int row = FindStatusIndexById(statusDictIds, statusDictCount, statusIds[k]);
                int col = FindCourierIndex(uniqueCouriers, uniqueCourierCount, couriers[k]);

                if (row >= 0 && col >= 0)
                {
                    if (sumMode)
                    {
                        grid[row, col] += sums[k];
                    }
                    else
                    {
                        grid[row, col] += 1;
                    }
                }
            }

            return grid;
        }

        static void PrintPivotTable(
            double[,] grid,
            string[] statusDictNames,
            int statusDictCount,
            string[] uniqueCouriers,
            int uniqueCourierCount,
            bool sumMode)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            string title = sumMode ? "=== Зведена таблиця: сума замовлень (грн) ===" : "=== Зведена таблиця: кількість замовлень ===";
            Console.WriteLine(title);

            int totalWidth = 18 + cols * 16 + 14;
            Console.Write(Fit("Статус", 18));
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{Fit(uniqueCouriers[j], 15),16}");
            }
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

                    if (sumMode)
                    {
                        Console.Write($"{val,16:F2}");
                    }
                    else
                    {
                        Console.Write($"{val,16:F0}");
                    }
                }

                grandTotal += rowTotal;
                if (sumMode)
                {
                    Console.WriteLine($"{rowTotal,14:F2}");
                }
                else
                {
                    Console.WriteLine($"{rowTotal,14:F0}");
                }
            }

            Console.WriteLine(new string('-', totalWidth));
            Console.Write(Fit("Разом", 18));

            double sumOfColTotals = 0;
            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                if (sumMode)
                {
                    Console.Write($"{colTotals[j],16:F2}");
                }
                else
                {
                    Console.Write($"{colTotals[j],16:F0}");
                }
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
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            ref int count,
            ref int nextId,
            int capacity,
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            int statusDictCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return;
            }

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

            string client = ReadNameText("Клієнт: ", 2, 40);
            string address = ReadAddressText("Адреса доставки: ", 4, 60);
            string content = ReadContentText("Склад замовлення: ", 3, 80);
            double sum = ReadDouble("Сума замовлення (грн): ", 0.01, 100000.0);
            string courier = ReadNameText("Кур'єр: ", 2, 40);
            string acceptedTime = ReadTime("Час прийняття (ГГ:ХХ): ");
            string deliveryTime = ReadTime("Час доставки (ГГ:ХХ): ");
            int statusId = ReadActiveStatusId(statusDictIds, statusDictNames, statusDictActive, statusDictCount);

            ids[count] = nextId;
            clients[count] = client;
            addresses[count] = address;
            orderContents[count] = content;
            sums[count] = sum;
            couriers[count] = courier;
            acceptedTimes[count] = acceptedTime;
            deliveryTimes[count] = deliveryTime;
            statusIds[count] = statusId;

            count++;
            nextId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"\nДодано замовлення №{ids[count - 1]}.");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",3} {Fit("Клієнт", 16)} {Fit("Адреса", 18)} {Fit("Склад замовлення", 22)} {"Сума",9} {Fit("Кур'єр", 15)} {"Прийнято",9} {"Доставл.",9} {Fit("Статус", 14)}");
            Console.WriteLine(new string('-', 123));
        }

        static void PrintOrderRow(
            int id,
            string client,
            string address,
            string content,
            double sum,
            string courier,
            string acceptedTime,
            string deliveryTime,
            string statusName)
        {
            Console.WriteLine($"{id,3} {Fit(client, 16)} {Fit(address, 18)} {Fit(content, 22)} {sum,9:F2} {Fit(courier, 15)} {acceptedTime,9} {deliveryTime,9} {Fit(statusName, 14)}");
        }

        static void SearchOrders(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count,
            int[] statusDictIds,
            string[] statusDictNames,
            int statusDictCount)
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

            if (mode == 1)
            {
                string query = Normalize(ReadLineSafe("Введіть частину імені клієнта: "));
                if (query.Length == 0)
                {
                    Console.WriteLine("Нічого шукати.");
                    return;
                }

                bool startsWithOnly = ReadStartsWithMode();
                SearchByTextField(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count, clients, query, startsWithOnly, statusDictIds, statusDictNames, statusDictCount);
            }
            else if (mode == 2)
            {
                string query = Normalize(ReadLineSafe("Введіть частину імені кур'єра: "));
                if (query.Length == 0)
                {
                    Console.WriteLine("Нічого шукати.");
                    return;
                }

                bool startsWithOnly = ReadStartsWithMode();
                SearchByTextField(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count, couriers, query, startsWithOnly, statusDictIds, statusDictNames, statusDictCount);
            }
            else if (mode == 3)
            {
                double from = ReadDouble("Мінімальна сума замовлення (грн): ", 0.0, 100000.0);
                double to = ReadDouble("Максимальна сума замовлення (грн): ", 0.0, 100000.0);
                SearchBySumRange(ids, clients, addresses, orderContents, sums, couriers, acceptedTimes, deliveryTimes, statusIds, count, from, to, statusDictIds, statusDictNames, statusDictCount);
            }
            else
            {
                string query = Normalize(ReadLineSafe("Введіть пошуковий запит: "));
                if (query.Length == 0)
                {
                    Console.WriteLine("Нічого шукати.");
                    return;
                }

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
            return Console.ReadLine() ?? "";
        }

        static void SearchByTextField(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count,
            string[] targetField,
            string query,
            bool startsWithOnly,
            int[] statusDictIds,
            string[] statusDictNames,
            int statusDictCount)
        {
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (MatchesText(targetField[i], query, startsWithOnly))
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    string statusName = GetStatusName(statusDictIds, statusDictNames, statusDictCount, statusIds[i]);
                    PrintOrderRow(ids[i], clients[i], addresses[i], orderContents[i], sums[i], couriers[i], acceptedTimes[i], deliveryTimes[i], statusName);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 123));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void SearchAcrossAllTextFields(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count,
            string query,
            bool startsWithOnly,
            int[] statusDictIds,
            string[] statusDictNames,
            int statusDictCount)
        {
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                string statusName = GetStatusName(statusDictIds, statusDictNames, statusDictCount, statusIds[i]);
                string matchedFields = "";

                if (MatchesText(clients[i], query, startsWithOnly))
                {
                    matchedFields = AppendMatchedField(matchedFields, "Клієнт");
                }
                if (MatchesText(addresses[i], query, startsWithOnly))
                {
                    matchedFields = AppendMatchedField(matchedFields, "Адреса");
                }
                if (MatchesText(orderContents[i], query, startsWithOnly))
                {
                    matchedFields = AppendMatchedField(matchedFields, "Склад замовлення");
                }
                if (MatchesText(couriers[i], query, startsWithOnly))
                {
                    matchedFields = AppendMatchedField(matchedFields, "Кур'єр");
                }
                if (MatchesText(statusName, query, startsWithOnly))
                {
                    matchedFields = AppendMatchedField(matchedFields, "Статус");
                }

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

            if (found == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 116));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static string AppendMatchedField(string current, string fieldName)
        {
            if (current.Length == 0)
            {
                return fieldName;
            }
            return current + ", " + fieldName;
        }

        static void SearchBySumRange(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count,
            double from,
            double to,
            int[] statusDictIds,
            string[] statusDictNames,
            int statusDictCount)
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
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    string statusName = GetStatusName(statusDictIds, statusDictNames, statusDictCount, statusIds[i]);
                    PrintOrderRow(ids[i], clients[i], addresses[i], orderContents[i], sums[i], couriers[i], acceptedTimes[i], deliveryTimes[i], statusName);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"Замовлень із сумою від {from:F2} до {to:F2} грн не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 123));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void EditOrder(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count,
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            int statusDictCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть номер замовлення для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Замовлення №{id} не знайдено.");
                return;
            }

            Console.WriteLine($"\nРедагування замовлення №{ids[index]} (порожній Enter залишає поточне значення):");

            string newClient = ReadOptionalNameText($"Клієнт [{clients[index]}]: ", clients[index], 2, 40);
            string newAddress = ReadOptionalAddressText($"Адреса доставки [{addresses[index]}]: ", addresses[index], 4, 60);
            string newContent = ReadOptionalContentText($"Склад замовлення [{orderContents[index]}]: ", orderContents[index], 3, 80);
            double newSum = ReadOptionalDouble($"Сума замовлення [{sums[index]:F2}]: ", sums[index], 0.01, 100000.0);
            string newCourier = ReadOptionalNameText($"Кур'єр [{couriers[index]}]: ", couriers[index], 2, 40);
            string newAccepted = ReadOptionalTime($"Час прийняття [{acceptedTimes[index]}]: ", acceptedTimes[index]);
            string newDelivered = ReadOptionalTime($"Час доставки [{deliveryTimes[index]}]: ", deliveryTimes[index]);

            string currentStatusName = GetStatusName(statusDictIds, statusDictNames, statusDictCount, statusIds[index]);
            int newStatus = ReadOptionalActiveStatusId(
                $"Код статусу [{statusIds[index]} - {currentStatusName}]: ",
                statusIds[index],
                statusDictIds,
                statusDictNames,
                statusDictActive,
                statusDictCount);

            bool changed = newClient != clients[index]
                || newAddress != addresses[index]
                || newContent != orderContents[index]
                || newSum != sums[index]
                || newCourier != couriers[index]
                || newAccepted != acceptedTimes[index]
                || newDelivered != deliveryTimes[index]
                || newStatus != statusIds[index];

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
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            ref int count,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть номер замовлення для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Замовлення №{id} не знайдено.");
                return;
            }

            bool confirmed = ReadYesNo($"Справді видалити замовлення №{id} ({clients[index]})? (так/ні): ");
            if (!confirmed)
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

        static int ParseTimeToMinutes(string time)
        {
            string[] parts = time.Split(':');
            int hours = int.Parse(parts[0]);
            int minutes = int.Parse(parts[1]);
            return hours * 60 + minutes;
        }

        static double CalculateAverageDeliveryTime(string[] acceptedTimes, string[] deliveryTimes, int count)
        {
            if (count == 0)
            {
                return 0;
            }

            int totalMinutes = 0;
            for (int i = 0; i < count; i++)
            {
                int duration = ParseTimeToMinutes(deliveryTimes[i]) - ParseTimeToMinutes(acceptedTimes[i]);
                if (duration < 0)
                {
                    duration += 24 * 60;
                }
                totalMinutes += duration;
            }

            return (double)totalMinutes / count;
        }

        static double CalculateCourierAverageDeliveryTime(
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int count,
            string courierName)
        {
            int totalMinutes = 0;
            int courierOrders = 0;

            for (int i = 0; i < count; i++)
            {
                if (couriers[i] == courierName)
                {
                    int duration = ParseTimeToMinutes(deliveryTimes[i]) - ParseTimeToMinutes(acceptedTimes[i]);
                    if (duration < 0)
                    {
                        duration += 24 * 60;
                    }
                    totalMinutes += duration;
                    courierOrders++;
                }
            }

            return courierOrders > 0 ? (double)totalMinutes / courierOrders : 0;
        }

        static void CalculateSummary(
            int[] ids,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int count,
            out double totalSum,
            out double averageSum,
            out double minSum,
            out int minId,
            out double maxSum,
            out int maxId,
            out double averageDeliveryMinutes,
            out string[] uniqueCouriers,
            out double[] courierAvgMinutes,
            out int uniqueCourierCount)
        {
            if (count <= 0)
            {
                totalSum = 0;
                averageSum = 0;
                minSum = 0;
                minId = 0;
                maxSum = 0;
                maxId = 0;
                averageDeliveryMinutes = 0;
                uniqueCouriers = new string[0];
                courierAvgMinutes = new double[0];
                uniqueCourierCount = 0;
                return;
            }

            totalSum = 0;
            minSum = sums[0];
            minId = ids[0];
            maxSum = sums[0];
            maxId = ids[0];
            int totalDeliveryMinutes = 0;

            uniqueCouriers = new string[count];
            int[] courierMinutes = new int[count];
            int[] courierOrderCounts = new int[count];
            uniqueCourierCount = 0;

            for (int i = 0; i < count; i++)
            {
                totalSum += sums[i];

                if (sums[i] < minSum)
                {
                    minSum = sums[i];
                    minId = ids[i];
                }

                if (sums[i] > maxSum)
                {
                    maxSum = sums[i];
                    maxId = ids[i];
                }

                int duration = ParseTimeToMinutes(deliveryTimes[i]) - ParseTimeToMinutes(acceptedTimes[i]);
                if (duration < 0)
                {
                    duration += 24 * 60;
                }
                totalDeliveryMinutes += duration;

                int courierIndex = -1;
                for (int j = 0; j < uniqueCourierCount; j++)
                {
                    if (uniqueCouriers[j] == couriers[i])
                    {
                        courierIndex = j;
                        break;
                    }
                }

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

        static void ShowSummary(
            int[] ids,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculateSummary(
                ids,
                sums,
                couriers,
                acceptedTimes,
                deliveryTimes,
                count,
                out double totalSum,
                out double averageSum,
                out double minSum,
                out int minId,
                out double maxSum,
                out int maxId,
                out double averageDeliveryMinutes,
                out string[] uniqueCouriers,
                out double[] courierAvgMinutes,
                out int uniqueCourierCount);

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
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            int count,
            int[] statusDictIds,
            string[] statusDictNames,
            int statusDictCount)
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

            double overallAverage = CalculateAverageDeliveryTime(acceptedTimes, deliveryTimes, count);
            Console.WriteLine($"Загальний середній час доставки: {overallAverage:F1} хв.");
            Console.WriteLine("Середній час доставки по кур'єрах:");

            for (int i = 0; i < count; i++)
            {
                bool alreadyPrinted = false;
                for (int j = 0; j < i; j++)
                {
                    if (couriers[j] == couriers[i])
                    {
                        alreadyPrinted = true;
                        break;
                    }
                }

                if (!alreadyPrinted)
                {
                    double courierAvg = CalculateCourierAverageDeliveryTime(couriers, acceptedTimes, deliveryTimes, count, couriers[i]);
                    Console.WriteLine($"- {couriers[i]}: {courierAvg:F1} хв");
                }
            }
        }

        static void SeedSampleOrders(
            int[] ids,
            string[] clients,
            string[] addresses,
            string[] orderContents,
            double[] sums,
            string[] couriers,
            string[] acceptedTimes,
            string[] deliveryTimes,
            int[] statusIds,
            ref int count,
            ref int nextId,
            int capacity,
            int[] statusDictIds,
            string[] statusDictNames,
            bool[] statusDictActive,
            ref int statusDictCount,
            ref int nextStatusDictId,
            int statusCapacity,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!EnsureAdminRole(currentRole))
            {
                return;
            }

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
                if (count == capacity)
                {
                    break;
                }

                ids[count] = nextId;
                clients[count] = Normalize(sampleClients[i]);
                addresses[count] = Normalize(sampleAddresses[i]);
                orderContents[count] = Normalize(sampleContents[i]);
                sums[count] = sampleSums[i];
                couriers[count] = Normalize(sampleCouriers[i]);
                acceptedTimes[count] = sampleAccepted[i];
                deliveryTimes[count] = sampleDelivered[i];
                statusIds[count] = sampleStatuses[i];

                count++;
                nextId++;
                added++;
            }

            if (addedStatuses || added > 0)
            {
                hasUnsavedChanges = true;
            }

            if (added == 0)
            {
                Console.WriteLine("Сховище вже заповнене.");
            }
            else
            {
                Console.WriteLine($"Додано {added} тестових записів.");
            }
        }
    }
}