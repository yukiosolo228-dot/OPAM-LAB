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
                    case "3":
                        SearchTicketsMenu(ids, ticketNumbers, patientNames, specialtyIds, rooms, dates, times, attended, ticketCount);
                        Pause();
                        break;
                    case "4":
                        EditTicket(ids, ticketNumbers, patientNames, specialtyIds, rooms, dates, times, attended, ticketCount);
                        Pause();
                        break;
                    case "5":
                        DeleteTicket(ids, ticketNumbers, patientNames, specialtyIds, rooms, dates, times, attended, ref ticketCount);
                        Pause();
                        break;
                    case "6":
                        ShowTicketSummary(ids, specialtyIds, attended, ticketCount);
                        Pause();
                        break;
                    case "7":
                        SeedTickets(ids, ticketNumbers, patientNames, specialtyIds, rooms, dates, times, attended, ref ticketCount, ref nextId, Capacity);
                        Pause();
                        break;
                    case "8": ShowAbout(); Pause(); break;
                    case "9": ShowCostTable(); Pause(); break;
                    case "10": ShowWorkloadTable(); Pause(); break;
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
            Console.WriteLine("3 — знайти запис за умовою");
            Console.WriteLine("4 — змінити запис за номером");
            Console.WriteLine("5 — видалити запис за номером");
            Console.WriteLine("6 — підсумки за всіма записами");
            Console.WriteLine("7 — заповнити сховище тестовими даними (6 талонів)");
            Console.WriteLine("8 — довідка про програму");
            Console.WriteLine("9 — табулювання показників (таблиця)");
            Console.WriteLine("10 — зведена таблиця талонів за спеціальностями та днями");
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
            PrintTicketTableHeader();

            for (int i = 0; i < count; i++)
            {
                PrintTicketRow(ids[i], ticketNumbers[i], patientNames[i], specialtyIds[i], rooms[i], dates[i], times[i], attended[i]);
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

        // Виведення шапки таблиці талонів
        static void PrintTicketTableHeader()
        {
            Console.WriteLine($"{"№",4}  {"Талон",-10}{"Пацієнт",-18}{"Спец.",6}  {"Кабінет",-9}{"Дата",-12}{"Час",-7}{"Прийшов",8}");
            Console.WriteLine(new string('-', 76));
        }

        // Виведення одного рядка таблиці талонів
        static void PrintTicketRow(
            int id,
            string ticketNumber,
            string patientName,
            int specialtyId,
            string room,
            DateTime date,
            string time,
            bool isAttended)
        {
            string mark = isAttended ? "так" : "ні";
            Console.WriteLine($"{id,4}  {ticketNumber,-10}{patientName,-18}{specialtyId,6}  {room,-9}{date,-12:dd.MM.yyyy}{time,-7}{mark,8}");
        }

        // Лінійний пошук індексу запису за його номером (повертає -1, якщо не знайдено)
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

        // Підменю пошуку записів за умовою
        static void SearchTicketsMenu(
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

            Console.WriteLine("=== Пошук талонів ===");
            Console.WriteLine("1 — за частиною прізвища пацієнта");
            Console.WriteLine("2 — за діапазоном коду спеціальності");
            Console.Write("Ваш вибір: ");
            string? subChoice = Console.ReadLine();
            Console.WriteLine();

            switch (subChoice)
            {
                case "1":
                    SearchTicketsByPatient(ids, ticketNumbers, patientNames, specialtyIds, rooms, dates, times, attended, count);
                    break;
                case "2":
                    SearchTicketsBySpecialtyRange(ids, ticketNumbers, patientNames, specialtyIds, rooms, dates, times, attended, count);
                    break;
                default:
                    ShowInvalidChoice();
                    break;
            }
        }

        // Пошук записів за частиною прізвища пацієнта
        static void SearchTicketsByPatient(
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
            string query = ReadText("Введіть частину прізвища пацієнта: ");
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (patientNames[i].Contains(query))
                {
                    if (found == 0)
                    {
                        Console.WriteLine($"=== Результати пошуку за \"{query}\" ===");
                        PrintTicketTableHeader();
                    }

                    PrintTicketRow(ids[i], ticketNumbers[i], patientNames[i], specialtyIds[i], rooms[i], dates[i], times[i], attended[i]);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("Записів за таким запитом не знайдено.");
                return;
            }

            Console.WriteLine(new string('-', 76));
            Console.WriteLine($"Знайдено записів: {found}.");
        }

        // Пошук записів за діапазоном коду спеціальності
        static void SearchTicketsBySpecialtyRange(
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
            int from = ReadInt("Введіть нижню межу коду спеціальності (1–10): ", 1, 10);
            int to = ReadInt("Введіть верхню межу коду спеціальності (1–10): ", 1, 10);

            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа діапазону не може бути більшою за верхню.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (specialtyIds[i] >= from && specialtyIds[i] <= to)
                {
                    if (found == 0)
                    {
                        Console.WriteLine($"=== Талони з кодом спеціальності від {from} до {to} ===");
                        PrintTicketTableHeader();
                    }

                    PrintTicketRow(ids[i], ticketNumbers[i], patientNames[i], specialtyIds[i], rooms[i], dates[i], times[i], attended[i]);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"Записів із кодом спеціальності в діапазоні {from}..{to} не знайдено.");
                return;
            }

            Console.WriteLine(new string('-', 76));
            Console.WriteLine($"Знайдено записів: {found}.");
        }

        // Редагування запису за номером (порожній Enter залишає поле без змін)
        static void EditTicket(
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

            int id = ReadInt("Введіть номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} не знайдено.");
                return;
            }

            Console.WriteLine($"Редагування талона №{ids[index]} (порожній Enter — залишити без змін):");

            Console.Write($"Номер талона [{ticketNumbers[index]}]: ");
            string numberInput = (Console.ReadLine() ?? "").Trim();
            if (numberInput.Length > 0)
            {
                ticketNumbers[index] = numberInput;
            }

            Console.Write($"Прізвище пацієнта [{patientNames[index]}]: ");
            string patientInput = (Console.ReadLine() ?? "").Trim();
            if (patientInput.Length > 0)
            {
                patientNames[index] = patientInput;
            }

            while (true)
            {
                Console.Write($"Код спеціальності лікаря (1–10) [{specialtyIds[index]}]: ");
                string specInput = (Console.ReadLine() ?? "").Trim();
                if (specInput.Length == 0)
                {
                    break;
                }

                if (int.TryParse(specInput, out int newSpec) && newSpec >= 1 && newSpec <= 10)
                {
                    specialtyIds[index] = newSpec;
                    break;
                }

                Console.WriteLine("Помилка: введіть ціле число від 1 до 10 або натисніть Enter.");
            }

            Console.Write($"Кабінет [{rooms[index]}]: ");
            string roomInput = (Console.ReadLine() ?? "").Trim();
            if (roomInput.Length > 0)
            {
                rooms[index] = roomInput;
            }

            string[] dateFormats = { "dd.MM.yyyy", "d.M.yyyy" };
            while (true)
            {
                Console.Write($"Дата прийому (дд.мм.рррр) [{dates[index]:dd.MM.yyyy}]: ");
                string dateInput = (Console.ReadLine() ?? "").Trim();
                if (dateInput.Length == 0)
                {
                    break;
                }

                if (DateTime.TryParseExact(dateInput, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDate))
                {
                    dates[index] = newDate;
                    break;
                }

                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр або натисніть Enter.");
            }

            string[] timeFormats = { "HH:mm", "H:mm" };
            while (true)
            {
                Console.Write($"Час прийому (гг:хх) [{times[index]}]: ");
                string timeInput = (Console.ReadLine() ?? "").Trim();
                if (timeInput.Length == 0)
                {
                    break;
                }

                if (DateTime.TryParseExact(timeInput, timeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedTime))
                {
                    times[index] = parsedTime.ToString("HH:mm", CultureInfo.InvariantCulture);
                    break;
                }

                Console.WriteLine("Помилка: введіть час у форматі гг:хх або натисніть Enter.");
            }

            while (true)
            {
                string currentAttended = attended[index] ? "так" : "ні";
                Console.Write($"Чи прийшов пацієнт (так/ні) [{currentAttended}]: ");
                string attInput = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (attInput.Length == 0)
                {
                    break;
                }

                if (attInput == "так" || attInput == "т" || attInput == "yes" || attInput == "y")
                {
                    attended[index] = true;
                    break;
                }

                if (attInput == "ні" || attInput == "н" || attInput == "no" || attInput == "n")
                {
                    attended[index] = false;
                    break;
                }

                Console.WriteLine("Помилка: введіть «так», «ні» або натисніть Enter.");
            }

            Console.WriteLine($"Талон №{ids[index]} оновлено.");
        }

        // Видалення запису за номером зі зсувом усіх паралельних масивів вліво
        static void DeleteTicket(
            int[] ids,
            string[] ticketNumbers,
            string[] patientNames,
            int[] specialtyIds,
            string[] rooms,
            DateTime[] dates,
            string[] times,
            bool[] attended,
            ref int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            Console.Write($"Видалити талон №{id} ({ticketNumbers[index]}, {patientNames[index]})? (так/ні): ");
            string confirm = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                ticketNumbers[i] = ticketNumbers[i + 1];
                patientNames[i] = patientNames[i + 1];
                specialtyIds[i] = specialtyIds[i + 1];
                rooms[i] = rooms[i + 1];
                dates[i] = dates[i + 1];
                times[i] = times[i + 1];
                attended[i] = attended[i + 1];
            }

            count--;
            Console.WriteLine($"Талон №{id} видалено. Лишилося записів: {count}.");
        }

        // Виведення підсумків за всіма записами (Рівень Б)
        static void ShowTicketSummary(int[] ids, int[] specialtyIds, bool[] attended, int count)
        {
            if (!TryCalculateTicketSummary(
                ids,
                specialtyIds,
                attended,
                count,
                out int totalCount,
                out int missedCount,
                out int minSpecialty,
                out int minRecordId,
                out int maxSpecialty,
                out int maxRecordId,
                out double averageSpecialty))
            {
                Console.WriteLine("Підсумки недоступні: сховище порожнє.");
                return;
            }

            Console.WriteLine("=== Підсумки за талонами ===");
            Console.WriteLine($"Кількість записів:                 {totalCount}");
            Console.WriteLine($"Пропущено талонів (не прийшов):    {missedCount}");
            Console.WriteLine($"Найменший код спеціальності:       {minSpecialty} (запис №{minRecordId})");
            Console.WriteLine($"Найбільший код спеціальності:      {maxSpecialty} (запис №{maxRecordId})");
            Console.WriteLine($"Середній код спеціальності:        {averageSpecialty:F2}");
        }

        // Обчислення всіх підсумків за один прохід масиву з поверненням через out-параметри
        static bool TryCalculateTicketSummary(
            int[] ids,
            int[] specialtyIds,
            bool[] attended,
            int count,
            out int totalCount,
            out int missedCount,
            out int minSpecialty,
            out int minRecordId,
            out int maxSpecialty,
            out int maxRecordId,
            out double averageSpecialty)
        {
            if (count <= 0)
            {
                totalCount = 0;
                missedCount = 0;
                minSpecialty = 0;
                minRecordId = 0;
                maxSpecialty = 0;
                maxRecordId = 0;
                averageSpecialty = 0;
                return false;
            }

            totalCount = count;
            missedCount = attended[0] ? 0 : 1;
            minSpecialty = specialtyIds[0];
            minRecordId = ids[0];
            maxSpecialty = specialtyIds[0];
            maxRecordId = ids[0];
            long sumSpecialty = specialtyIds[0];

            for (int i = 1; i < count; i++)
            {
                if (!attended[i])
                {
                    missedCount++;
                }

                int spec = specialtyIds[i];
                sumSpecialty += spec;

                if (spec < minSpecialty)
                {
                    minSpecialty = spec;
                    minRecordId = ids[i];
                }

                if (spec > maxSpecialty)
                {
                    maxSpecialty = spec;
                    maxRecordId = ids[i];
                }
            }

            averageSpecialty = (double)sumSpecialty / count;
            return true;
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