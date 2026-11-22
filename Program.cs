using System.Globalization;
using System.Text;

namespace Polyclinic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Налаштування для української мови в консолі
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            double[] values = new double[Capacity];
            int valuesCount = 0;

            // Паралельні масиви для головної сутності «Талон до лікаря»
            int[] ids = new int[Capacity];
            string[] ticketNumbers = new string[Capacity];
            string[] patientNames = new string[Capacity];
            int[] specialtyIds = new int[Capacity];
            string[] rooms = new string[Capacity];
            DateTime[] dates = new DateTime[Capacity];
            string[] times = new string[Capacity];
            bool[] attended = new bool[Capacity];
            int ticketCount = 0;
            int nextId = 1;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintTickets(ids, ticketNumbers, patientNames, specialtyIds, rooms, dates, times, attended, ticketCount);
                        Pause();
                        break;
                    case "2":
                        AddTicket(ids, ticketNumbers, patientNames, specialtyIds, rooms, dates, times, attended, ref ticketCount, ref nextId, Capacity);
                        Pause();
                        break;
                    case "3": ShowAbout(); Pause(); break;
                    case "4": ShowCostTable(); Pause(); break;
                    case "5": ShowWorkloadTable(); Pause(); break;
                    case "6": ShowStatistics(values, valuesCount); Pause(); break;
                    case "7":
                        if (valuesCount <= 0)
                        {
                            Console.WriteLine("Масив порожній, видаляти нічого.");
                        }
                        else
                        {
                            int number = ReadInt($"Введіть номер елемента для видалення (1..{Capacity}): ", 1, Capacity);
                            RemoveAt(values, ref valuesCount, number - 1);
                        }
                        Pause();
                        break;
                    case "8": RunReferenceDemo(); Pause(); break;
                    case "9":
                        SeedTickets(ids, ticketNumbers, patientNames, specialtyIds, rooms, dates, times, attended, ref ticketCount, ref nextId, Capacity);
                        Pause();
                        break;
                    case "0": running = false; ShowGoodbye(); break;
                    default: ShowInvalidChoice(); Pause(); break;
                }
            }
        }

        // Головне меню застосунку
        static void ShowMenu()
        {
            Console.WriteLine("=== Поліклініка ===");
            Console.WriteLine("Користувач: реєстратор_1");
            Console.WriteLine("1 — показати всі записи (талони до лікаря)");
            Console.WriteLine("2 — додати запис (талон до лікаря)");
            Console.WriteLine("3 — довідка про програму");
            Console.WriteLine("4 — табулювання показників (таблиця)");
            Console.WriteLine("5 — зведена таблиця талонів за спеціальностями та днями");
            Console.WriteLine("6 — показати статистику (тривалість прийому)");
            Console.WriteLine("7 — видалити значення тривалості за номером");
            Console.WriteLine("8 — демонстрація: значимий і посилальний типи");
            Console.WriteLine("9 — заповнити сховище тестовими даними (6 талонів)");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Додавання нового талона до лікаря в паралельні масиви
        static void AddTicket(
            int[] ids,
            string[] ticketNumbers,
            string[] patientNames,
            int[] specialtyIds,
            string[] rooms,
            DateTime[] dates,
            string[] times,
            bool[] attended,
            ref int count,
            ref int nextId,
            int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            string ticketNumber = ReadText("Номер талона (наприклад, Т-101): ");
            string patientName = ReadText("Прізвище пацієнта: ");
            int specialtyId = ReadInt("Код спеціальності лікаря (1–10): ", 1, 10);
            string room = ReadText("Кабінет (наприклад, 204): ");
            DateTime date = ReadDate("Дата прийому (дд.мм.рррр): ");
            string time = ReadTime("Час прийому (гг:хх): ");
            bool isAttended = ReadBool("Чи прийшов пацієнт (так/ні): ");

            ids[count] = nextId;
            ticketNumbers[count] = ticketNumber;
            patientNames[count] = patientName;
            specialtyIds[count] = specialtyId;
            rooms[count] = room;
            dates[count] = date;
            times[count] = time;
            attended[count] = isAttended;

            count++;
            nextId++;

            Console.WriteLine($"Додано талон №{ids[count - 1]} ({ticketNumber}) для пацієнта {patientName}.");
        }

        // Заповнення сховища 6 готовими тестовими записами без запитань
        static void SeedTickets(
            int[] ids,
            string[] ticketNumbers,
            string[] patientNames,
            int[] specialtyIds,
            string[] rooms,
            DateTime[] dates,
            string[] times,
            bool[] attended,
            ref int count,
            ref int nextId,
            int capacity)
        {
            string[] demoNumbers = { "Т-101", "Т-102", "Т-103", "Т-104", "Т-105", "Т-106" };
            string[] demoPatients = { "Коваленко", "Шевченко", "Бондаренко", "Мельник", "Ткаченко", "Савченко" };
            int[] demoSpecialties = { 1, 2, 1, 3, 2, 1 };
            string[] demoRooms = { "101", "205", "101", "312", "205", "101" };
            DateTime[] demoDates =
            {
                new DateTime(2026, 11, 20),
                new DateTime(2026, 11, 20),
                new DateTime(2026, 11, 21),
                new DateTime(2026, 11, 21),
                new DateTime(2026, 11, 22),
                new DateTime(2026, 11, 22)
            };
            string[] demoTimes = { "09:00", "09:30", "10:15", "11:00", "12:30", "14:00" };
            bool[] demoAttended = { true, false, false, true, false, true };

            int added = 0;
            for (int i = 0; i < demoNumbers.Length; i++)
            {
                if (count >= capacity)
                {
                    Console.WriteLine("Сховище заповнене: частину тестових записів не додано.");
                    break;
                }

                ids[count] = nextId;
                ticketNumbers[count] = demoNumbers[i];
                patientNames[count] = demoPatients[i];
                specialtyIds[count] = demoSpecialties[i];
                rooms[count] = demoRooms[i];
                dates[count] = demoDates[i];
                times[count] = demoTimes[i];
                attended[count] = demoAttended[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього в сховищі: {count}.");
        }

        // Виведення всіх талонів таблицею та підсумкової величини під нею
        static void PrintTickets(
            int[] ids,
            string[] ticketNumbers,
            string[] patientNames,
            int[] specialtyIds,
            string[] rooms,
            DateTime[] dates,
            string[] times,
            bool[] attended,
            int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("=== Талони до лікаря ===");
            Console.WriteLine($"{"№",4}  {"Талон",-10}{"Пацієнт",-18}{"Спец.",6}  {"Кабінет",-9}{"Дата",-12}{"Час",-7}{"Прийшов",8}");
            Console.WriteLine(new string('-', 76));

            for (int i = 0; i < count; i++)
            {
                string mark = attended[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4}  {ticketNumbers[i],-10}{patientNames[i],-18}{specialtyIds[i],6}  {rooms[i],-9}{dates[i],-12:dd.MM.yyyy}{times[i],-7}{mark,8}");
            }

            Console.WriteLine(new string('-', 76));
            Console.WriteLine($"\nЗаписів: {count}.");

            int missedTotal = CountMissedTickets(attended, count);
            Console.WriteLine($"Пропущено талонів усього: {missedTotal}.");

            // Деталізація пропущених талонів за кодом спеціальності (без колекцій/LINQ)
            for (int spec = 1; spec <= 10; spec++)
            {
                int missedBySpec = CountMissedBySpecialty(specialtyIds, attended, count, spec);
                if (missedBySpec > 0)
                {
                    Console.WriteLine($"  Код спеціальності {spec}: пропущено {missedBySpec}.");
                }
            }
        }

        // Підрахунок загальної кількості пропущених талонів (порожнє сховище -> 0)
        static int CountMissedTickets(bool[] attended, int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            int missed = 0;
            for (int i = 0; i < count; i++)
            {
                if (!attended[i])
                {
                    missed++;
                }
            }

            return missed;
        }

        // Підрахунок пропущених талонів для конкретного коду спеціальності
        static int CountMissedBySpecialty(int[] specialtyIds, bool[] attended, int count, int specialtyId)
        {
            if (count <= 0)
            {
                return 0;
            }

            int missed = 0;
            for (int i = 0; i < count; i++)
            {
                if (specialtyIds[i] == specialtyId && !attended[i])
                {
                    missed++;
                }
            }

            return missed;
        }

        // Додавання значення до масиву зі зміною лічильника через ref
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Масив заповнений, місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine($"Значення {newValue:F1} додано. Усього записів: {count}.");
        }

        // Видалення елемента за індексом зі зсувом решти вліво
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: неправильний номер елемента. Видалення не виконано.");
                return;
            }

            double removed = values[index];
            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            Console.WriteLine($"Елемент №{index + 1} ({removed:F1}) видалено. Залишилось записів: {count}.");
        }

        // Виведення вмісту масиву до count таблицею з номерами
        static void PrintValues(double[] values, int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine("=== Збережені значення (час прийому, хв) ===");
            Console.WriteLine($"{"№",-6}{"Значення",12}");
            Console.WriteLine(new string('-', 18));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,-6}{values[i],12:F1}");
            }
        }

        // Пошук найбільшого значення та його індексу через out-параметри
        static bool TryFindMax(double[] values, int count, out double maxValue, out int maxIndex)
        {
            if (count <= 0)
            {
                maxValue = 0;
                maxIndex = -1;
                return false;
            }

            maxValue = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }

            return true;
        }

        // Обчислення суми та середнього значення через out-параметри
        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        // Виведення статистики за масивом значень
        static void ShowStatistics(double[] values, int count)
        {
            if (!TryFindMax(values, count, out double maxValue, out int maxIndex))
            {
                Console.WriteLine("Статистика недоступна: масив порожній.");
                return;
            }

            CalculateStatistics(values, count, out double sum, out double average);

            Console.WriteLine("=== Статистика тривалості прийому ===");
            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Сума:              {sum:F1} хв");
            Console.WriteLine($"Середнє значення:  {average:F1} хв");
            Console.WriteLine($"Найбільше:         {maxValue:F1} хв (номер у списку: {maxIndex + 1})");
        }

        // Спроба змінити значимий параметр без ref (змінюється лише копія)
        static void TryChangeInt(int number)
        {
            number += 100;
        }

        // Зміна першого елемента масиву (масив передається за посиланням)
        static void ChangeFirstElement(double[] array)
        {
            if (array.Length > 0)
            {
                array[0] += 100;
            }
        }

        // Демонстрація різниці між передаванням значимого типу та масиву
        static void RunReferenceDemo()
        {
            Console.WriteLine("=== Демонстрація: значимий тип (int) vs посилальний (масив) ===");

            int value = 15;
            Console.WriteLine($"int до виклику TryChangeInt:        {value}");
            TryChangeInt(value);
            Console.WriteLine($"int після виклику TryChangeInt:     {value} (не змінився, бо передана копія)");

            Console.WriteLine();

            double[] demoArray = { 15.0, 25.0, 35.0 };
            Console.WriteLine($"array[0] до виклику ChangeFirstElement:    {demoArray[0]:F1}");
            ChangeFirstElement(demoArray);
            Console.WriteLine($"array[0] після виклику ChangeFirstElement: {demoArray[0]:F1} (змінився, бо передано посилання)");
        }

        // Повідомлення про невірний вибір
        static void ShowInvalidChoice()
        {
            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
        }

        // Прощання при виході
        static void ShowGoodbye()
        {
            Console.WriteLine("До побачення!");
        }

        // Пауза перед очищенням екрана
        static void Pause()
        {
            if (Console.IsInputRedirected) return;
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Пункт 3: Довідка про програму (Варіант 18)
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про застосунок ===");
            Console.WriteLine("Тема проєкту: Поліклініка (Варіант 18)");
            Console.WriteLine("Головна сутність: Талон до лікаря.");
            Console.WriteLine("Сутності: Користувач, Талон до лікаря, Спеціальність лікаря (довідник).");
            Console.WriteLine("Перелік полів та їх типи:");
            Console.WriteLine("  1. Номер талона — рядок (string)");
            Console.WriteLine("  2. Прізвище пацієнта — рядок (string)");
            Console.WriteLine("  3. Код спеціальності лікаря — ціле число (int)");
            Console.WriteLine("  4. Кабінет — рядок (string)");
            Console.WriteLine("  5. Дата — дата (DateTime)");
            Console.WriteLine("  6. Час — рядок (string)");
            Console.WriteLine("  7. Чи прийшов пацієнт — логічне (bool)");
            Console.WriteLine("Підсумкова величина: скільки талонів пропущено по кожному лікарю.");
        }

        // Пункт 4: Табулювання функції
        static void ShowCostTable()
        {
            Console.WriteLine("=== Табулювання показників (залежність часу від кількості пацієнтів у черзі) ===");
            double start = ReadDouble("Введіть початкову кількість пацієнтів (1..50): ", 1, 50);
            double end = ReadDouble($"Введіть кінцеву кількість пацієнтів ({start}..100): ", start, 100);
            double step = ReadDouble("Введіть крок табулювання (0.5..20): ", 0.5, 20);
            Console.WriteLine();

            PrintQueueTimeTable(start, end, step);
        }

        // Обчислення орієнтовного часу обслуговування черги (хв)
        static double CalculateQueueTime(double patientCount, double baseMinutes)
        {
            return patientCount * baseMinutes * (1.0 + 0.05 * patientCount);
        }

        // Виведення таблиці табулювання часу черги за межами та кроком
        static void PrintQueueTimeTable(double start, double end, double step)
        {
            if (step <= 0 || start > end)
            {
                Console.WriteLine("Некоректні межі або крок табулювання.");
                return;
            }

            double baseMinutes = 15.0;

            Console.WriteLine($"{"Пацієнтів у черзі",-20}{"Орієнтовний час (хв)",20}");
            Console.WriteLine(new string('-', 40));

            for (double count = start; count <= end + 1e-9; count += step)
            {
                double totalTime = CalculateQueueTime(count, baseMinutes);
                Console.WriteLine($"{count,-20:F1}{totalTime,20:F1}");
            }
        }

        // Пункт 5: Зведена таблиця на два входи з підсумками
        static void ShowWorkloadTable()
        {
            Console.WriteLine("=== Зведена таблиця: видані талони за спеціальностями та днями ===");

            int rows = ReadInt("Введіть кількість спеціальностей (рядків, 1..20): ", 1, 20);
            int cols = ReadInt("Введіть кількість днів (стовпців, 1..14): ", 1, 14);
            Console.WriteLine();

            int[,] table = GenerateWorkloadTable(rows, cols);
            PrintWorkloadTable(table);
        }

        // Генерація таблиці завантаження спеціальностей випадковими значеннями
        static int[,] GenerateWorkloadTable(int rows, int cols)
        {
            int[,] table = new int[rows, cols];
            Random rand = new Random();

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    table[r, c] = rand.Next(2, 20);
                }
            }

            return table;
        }

        // Виведення зведеної таблиці та підсумків за рядками і стовпцями
        static void PrintWorkloadTable(int[,] table)
        {
            int rows = table.GetLength(0);
            int cols = table.GetLength(1);
            if (rows <= 0 || cols <= 0)
            {
                Console.WriteLine("Нема чого виводити.");
                return;
            }

            // Шапка таблиці
            Console.Write($"{"Спеціальн.",-12}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{("День " + c),8}");
            }
            Console.WriteLine($"{"Підсумок",10}");
            Console.WriteLine(new string('-', 12 + cols * 8 + 10));

            int grandTotal = 0;
            int[] colSums = new int[cols];

            for (int r = 0; r < rows; r++)
            {
                Console.Write($"{("Лікар " + (r + 1)),-12}");
                int rowSum = 0;

                for (int c = 0; c < cols; c++)
                {
                    Console.Write($"{table[r, c],8}");
                    rowSum += table[r, c];
                    colSums[c] += table[r, c];
                }

                Console.WriteLine($"{rowSum,10}");
                grandTotal += rowSum;
            }

            Console.WriteLine(new string('-', 12 + cols * 8 + 10));

            // Рядок підсумків
            Console.Write($"{"Підсумок",-12}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colSums[c],8}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }

        // Безпечне введення дійсного числа в заданих межах
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                string normalized = (input ?? "").Trim().Replace(',', '.');

                if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }

                return value;
            }
        }

        // Безпечне введення цілого числа в заданих межах
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!int.TryParse((input ?? "").Trim(), out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }

                return value;
            }
        }

        // Безпечне введення непорожнього рядка
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }

                Console.WriteLine("Помилка: рядок не може бути порожнім. Спробуйте ще раз.");
            }
        }

        // Безпечне введення дати у форматі дд.мм.рррр
        static DateTime ReadDate(string prompt)
        {
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy" };
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр (наприклад, 22.11.2026).");
            }
        }

        // Безпечне введення часу у форматі гг:хх
        static string ReadTime(string prompt)
        {
            string[] formats = { "HH:mm", "H:mm" };
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedTime))
                {
                    return parsedTime.ToString("HH:mm", CultureInfo.InvariantCulture);
                }

                Console.WriteLine("Помилка: введіть час у форматі гг:хх (наприклад, 09:30).");
            }
        }

        // Безпечне введення логічної відповіді (так/ні)
        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

                if (input == "так" || input == "т" || input == "yes" || input == "y")
                {
                    return true;
                }

                if (input == "ні" || input == "н" || input == "no" || input == "n")
                {
                    return false;
                }

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }
    }
}