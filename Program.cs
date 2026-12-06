using System.Globalization;
using System.Text;

namespace Polyclinic
{
    internal class Program
    {
        const int Capacity = 100;
        static readonly int[] ids = new int[Capacity];
        static readonly string[] ticketNumbers = new string[Capacity];
        static readonly string[] patientNames = new string[Capacity];
        static readonly int[] specialtyIds = new int[Capacity];
        static readonly string[] rooms = new string[Capacity];
        static readonly DateTime[] dates = new DateTime[Capacity];
        static readonly string[] times = new string[Capacity];
        static readonly bool[] attended = new bool[Capacity];
        static int count = 0;
        static int nextId = 1;

        const int CatCapacity = 20;
        static readonly int[] catIds = new int[CatCapacity];
        static readonly string[] catNames = new string[CatCapacity];
        static readonly bool[] catActive = new bool[CatCapacity];
        static int catCount = 0;
        static int nextCatId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": PrintTickets(); Pause(); break;
                    case "2": AddTicket(); Pause(); break;
                    case "3": SearchTicketsMenu(); Pause(); break;
                    case "4": EditTicket(); Pause(); break;
                    case "5": DeleteTicket(ref count); Pause(); break;
                    case "6": ShowPivotTable(); Pause(); break;
                    case "7": ShowTicketSummary(); Pause(); break;
                    case "8": SpecialtiesMenu(); Pause(); break;
                    case "9": SeedTickets(); Pause(); break;
                    case "10": ShowAbout(); Pause(); break;
                    case "0": running = false; Console.WriteLine("До побачення!"); break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Поліклініка ===");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — знайти запис за умовою");
            Console.WriteLine("4 — змінити запис за номером");
            Console.WriteLine("5 — видалити запис за номером");
            Console.WriteLine("6 — зведена таблиця (спеціальності × місяці)");
            Console.WriteLine("7 — підсумки за всіма записами");
            Console.WriteLine("8 — довідник спеціальностей");
            Console.WriteLine("9 — заповнити тестовими даними (6 талонів)");
            Console.WriteLine("10 — довідка про програму");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void AddTicket()
        {
            if (count >= Capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            if (!HasActiveSpecialty())
            {
                Console.WriteLine("Немає активних спеціальностей. Спочатку додайте або увімкніть спеціальність у довіднику (пункт 8).");
                return;
            }

            string ticketNumber = ReadText("Номер талона (наприклад, Т-101): ");
            string patientName = ReadText("Прізвище пацієнта: ");
            int specialtyId = ReadActiveSpecialtyId();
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

        static void SeedTickets()
        {
            if (catCount == 0)
            {
                string[] demoCats = { "Терапевт", "Хірург", "Окуліст", "Невролог" };
                for (int i = 0; i < demoCats.Length; i++)
                {
                    catIds[catCount] = nextCatId++;
                    catNames[catCount] = demoCats[i];
                    catActive[catCount] = true;
                    catCount++;
                }
            }

            string[] demoNumbers = { "Т-101", "Т-102", "Т-103", "Т-104", "Т-105", "Т-106" };
            string[] demoPatients = { "Коваленко", "Шевченко", "Бондаренко", "Мельник", "Ткаченко", "Савченко" };
            int[] demoSpecialties = { 1, 2, 1, 3, 2, 1 };
            string[] demoRooms = { "101", "205", "101", "312", "205", "101" };
            DateTime[] demoDates =
            {
                new DateTime(2026, 10, 20), new DateTime(2026, 10, 22), new DateTime(2026, 11, 15),
                new DateTime(2026, 11, 21), new DateTime(2026, 12, 2), new DateTime(2026, 12, 5)
            };
            string[] demoTimes = { "09:00", "09:30", "10:15", "11:00", "12:30", "14:00" };
            bool[] demoAttended = { true, false, false, true, false, true };

            int added = 0;
            for (int i = 0; i < demoNumbers.Length; i++)
            {
                if (count >= Capacity)
                {
                    Console.WriteLine("Сховище заповнене: частину тестових записів не додано.");
                    break;
                }

                ids[count] = nextId++;
                ticketNumbers[count] = demoNumbers[i];
                patientNames[count] = demoPatients[i];
                specialtyIds[count] = demoSpecialties[i];
                rooms[count] = demoRooms[i];
                dates[count] = demoDates[i];
                times[count] = demoTimes[i];
                attended[count] = demoAttended[i];
                count++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього в сховищі: {count}.");
        }

        static void PrintTickets()
        {
            if (count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("=== Талони до лікаря ===");
            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintTicketRow(i);
            }
            Console.WriteLine(new string('-', 88));
            Console.WriteLine($"\nЗаписів: {count}.");

            int missedTotal = CountMissedTickets(attended, count);
            Console.WriteLine($"Пропущено талонів усього: {missedTotal}.");
        }

        static int CountMissedTickets(bool[] attendedFlags, int recordCount)
        {
            int missed = 0;
            for (int i = 0; i < recordCount; i++)
            {
                if (!attendedFlags[i]) missed++;
            }
            return missed;
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4}  {"Талон",-10}{"Пацієнт",-18}{"Спеціальність",-18}{"Кабінет",-9}{"Дата",-12}{"Час",-7}{"Прийшов",8}");
            Console.WriteLine(new string('-', 88));
        }

        static void PrintTicketRow(int i)
        {
            string mark = attended[i] ? "так" : "ні";
            Console.WriteLine($"{ids[i],4}  {ticketNumbers[i],-10}{patientNames[i],-18}{SpecialtyName(specialtyIds[i]),-18}{rooms[i],-9}{dates[i],-12:dd.MM.yyyy}{times[i],-7}{mark,8}");
        }

        static int FindIndexById(int[] idArray, int recordCount, int id)
        {
            for (int i = 0; i < recordCount; i++)
            {
                if (idArray[i] == id) return i;
            }
            return -1;
        }

        static int SpecialtyIndex(int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id) return i;
            }
            return -1;
        }

        static string SpecialtyName(int id)
        {
            int idx = SpecialtyIndex(id);
            return idx >= 0 ? catNames[idx] : "(невідома)";
        }

        static void SpecialtiesMenu()
        {
            Console.WriteLine("=== Довідник спеціальностей ===");
            Console.WriteLine("1 — показати всі спеціальності\n2 — додати спеціальність\n3 — вимкнути / увімкнути спеціальність");
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1") PrintSpecialties();
            else if (choice == "2") AddSpecialty();
            else if (choice == "3") ToggleSpecialty();
            else Console.WriteLine("Немає такого пункту.");
        }

        static void PrintSpecialties()
        {
            if (catCount <= 0)
            {
                Console.WriteLine("Довідник спеціальностей порожній.");
                return;
            }

            Console.WriteLine($"{"Код",4}  {"Назва",-22}{"Статус",-10}\n{new string('-', 38)}");
            for (int i = 0; i < catCount; i++)
            {
                string status = catActive[i] ? "активна" : "вимкнена";
                Console.WriteLine($"{catIds[i],4}  {catNames[i],-22}{status,-10}");
            }
        }

        static void AddSpecialty()
        {
            if (catCount >= CatCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }

            string name = ReadText("Назва спеціальності: ");
            for (int i = 0; i < catCount; i++)
            {
                if (catNames[i].ToLower() == name.ToLower())
                {
                    Console.WriteLine("Така спеціальність уже є в довіднику.");
                    return;
                }
            }

            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            Console.WriteLine($"Додано спеціальність №{catIds[catCount - 1]}: {name}.");
        }

        static void ToggleSpecialty()
        {
            if (catCount <= 0)
            {
                Console.WriteLine("Довідник спеціальностей порожній.");
                return;
            }

            PrintSpecialties();
            int id = ReadInt("Код спеціальності для зміни статусу: ", 1, int.MaxValue);
            int idx = SpecialtyIndex(id);
            if (idx == -1)
            {
                Console.WriteLine("Спеціальності з таким кодом не знайдено.");
                return;
            }

            catActive[idx] = !catActive[idx];
            Console.WriteLine($"Спеціальність «{catNames[idx]}» тепер {(catActive[idx] ? "активна" : "вимкнена")}.");
        }

        static void SearchTicketsMenu()
        {
            if (count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("1 — за частиною прізвища пацієнта\n2 — за діапазоном коду спеціальності");
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1") SearchByPatient();
            else if (choice == "2") SearchBySpecialtyRange();
            else Console.WriteLine("Немає такого пункту.");
        }

        static void SearchByPatient()
        {
            string query = ReadText("Введіть частину прізвища: ");
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (patientNames[i].Contains(query))
                {
                    if (found == 0) PrintTableHeader();
                    PrintTicketRow(i);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine("Записів за таким запитом не знайдено.");
            else Console.WriteLine($"{new string('-', 88)}\nЗнайдено записів: {found}.");
        }

        static void SearchBySpecialtyRange()
        {
            int from = ReadInt("Нижня межа коду спеціальності (1–20): ", 1, CatCapacity);
            int to = ReadInt("Верхня межа коду спеціальності (1–20): ", 1, CatCapacity);
            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (specialtyIds[i] >= from && specialtyIds[i] <= to)
                {
                    if (found == 0) PrintTableHeader();
                    PrintTicketRow(i);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"Записів у діапазоні {from}..{to} не знайдено.");
            else Console.WriteLine($"{new string('-', 88)}\nЗнайдено записів: {found}.");
        }

        static void EditTicket()
        {
            if (count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            int id = ReadInt("Номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} не знайдено.");
                return;
            }

            Console.WriteLine($"Редагування талона №{id} (порожній Enter — залишити без змін):");
            ticketNumbers[index] = EditText("Номер талона", ticketNumbers[index]);
            patientNames[index] = EditText("Прізвище пацієнта", patientNames[index]);
            specialtyIds[index] = EditSpecialtyId(specialtyIds[index]);
            rooms[index] = EditText("Кабінет", rooms[index]);
            dates[index] = EditDate("Дата (дд.мм.рррр)", dates[index]);
            times[index] = EditTime("Час (гг:хх)", times[index]);
            attended[index] = EditBool("Чи прийшов пацієнт (так/ні)", attended[index]);
            Console.WriteLine($"Талон №{id} оновлено.");
        }

        static void DeleteTicket(ref int recordCount)
        {
            if (recordCount <= 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, recordCount, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            Console.Write($"Видалити талон №{id} ({ticketNumbers[index]}, {patientNames[index]})? (так/ні): ");
            if ((Console.ReadLine() ?? "").Trim().ToLowerInvariant() != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < recordCount - 1; i++)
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

            recordCount--;
            Console.WriteLine($"Талон №{id} видалено. Лишилося записів: {recordCount}.");
        }

        static void ShowTicketSummary()
        {
            if (!TryCalculateTicketSummary(ids, specialtyIds, attended, count,
                out int total, out int missed, out int minSpec, out int minId, out int maxSpec, out int maxId, out double avgSpec))
            {
                Console.WriteLine("Підсумки недоступні: сховище порожнє.");
                return;
            }

            Console.WriteLine("=== Підсумки за талонами ===");
            Console.WriteLine($"Кількість записів:              {total}");
            Console.WriteLine($"Пропущено талонів:              {missed}");
            Console.WriteLine($"Найменший код спеціальності:    {minSpec} (запис №{minId})");
            Console.WriteLine($"Найбільший код спеціальності:   {maxSpec} (запис №{maxId})");
            Console.WriteLine($"Середній код спеціальності:     {avgSpec:F2}");
        }

        static bool TryCalculateTicketSummary(
            int[] idArray, int[] specArray, bool[] attArray, int recordCount,
            out int total, out int missed, out int minSpec, out int minId, out int maxSpec, out int maxId, out double avgSpec)
        {
            if (recordCount <= 0)
            {
                total = missed = minSpec = minId = maxSpec = maxId = 0;
                avgSpec = 0;
                return false;
            }

            total = recordCount;
            missed = attArray[0] ? 0 : 1;
            minSpec = maxSpec = specArray[0];
            minId = maxId = idArray[0];
            long sumSpec = specArray[0];

            for (int i = 1; i < recordCount; i++)
            {
                if (!attArray[i]) missed++;
                int spec = specArray[i];
                sumSpec += spec;
                if (spec < minSpec) { minSpec = spec; minId = idArray[i]; }
                if (spec > maxSpec) { maxSpec = spec; maxId = idArray[i]; }
            }

            avgSpec = (double)sumSpec / recordCount;
            return true;
        }

        static void ShowPivotTable()
        {
            if (catCount <= 0 || count <= 0)
            {
                Console.WriteLine("Недостатньо даних: заповніть довідник спеціальностей і талони.");
                return;
            }

            Console.WriteLine("Режим зведеної таблиці:\n1 — кількість усіх талонів\n2 — кількість пропущених талонів");
            int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            bool onlyMissed = mode == 2;

            int[,] grid = BuildGrid(onlyMissed);
            PrintPivotTable(grid, onlyMissed);
        }

        static int[,] BuildGrid(bool onlyMissed)
        {
            int[,] grid = new int[catCount, 12];
            for (int k = 0; k < count; k++)
            {
                int row = SpecialtyIndex(specialtyIds[k]);
                int col = dates[k].Month - 1;
                if (row >= 0 && col >= 0 && col < 12)
                {
                    if (!onlyMissed || !attended[k])
                    {
                        grid[row, col]++;
                    }
                }
            }
            return grid;
        }

        static void PrintPivotTable(int[,] grid, bool onlyMissed)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };

            Console.WriteLine(onlyMissed ? "\n=== Зведена таблиця: пропущені талони ===" : "\n=== Зведена таблиця: усі талони ===");
            Console.Write($"{"Спеціальність",-18}");
            for (int j = 0; j < cols; j++) Console.Write($"{months[j],4}");
            Console.WriteLine($"{"Разом",7}\n{new string('-', 18 + cols * 4 + 7)}");

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            for (int i = 0; i < rows; i++)
            {
                int rowTotal = 0;
                Console.Write($"{catNames[i],-18}");
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{grid[i, j],4}");
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                }
                Console.WriteLine($"{rowTotal,7}");
                grandTotal += rowTotal;
            }

            Console.WriteLine(new string('-', 18 + cols * 4 + 7));
            Console.Write($"{"Разом",-18}");
            int sumColTotals = 0;
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{colTotals[j],4}");
                sumColTotals += colTotals[j];
            }
            Console.WriteLine($"{grandTotal,7}");
            Console.WriteLine($"\nПеревірка: сума підсумків рядків = {grandTotal}, сума підсумків стовпців = {sumColTotals} ({(grandTotal == sumColTotals ? "збігаються" : "помилка")}).");
        }

        static void Pause()
        {
            if (Console.IsInputRedirected) return;
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Поліклініка (Варіант 18) ===");
            Console.WriteLine("Головна сутність: Талон до лікаря.");
            Console.WriteLine("Поля: Номер талона (string), Прізвище (string), Код спеціальності (int),");
            Console.WriteLine("      Кабінет (string), Дата (DateTime), Час (string), Чи прийшов (bool).");
            Console.WriteLine("Підсумкова величина: кількість пропущених талонів.");
        }

        static void ShowCostTable()
        {
            double start = ReadDouble("Початкова кількість пацієнтів (1..50): ", 1, 50);
            double end = ReadDouble($"Кінцева кількість пацієнтів ({start}..100): ", start, 100);
            double step = ReadDouble("Крок (0.5..20): ", 0.5, 20);

            Console.WriteLine($"\n{"Пацієнтів",-14}{"Час (хв)",12}\n{new string('-', 26)}");
            for (double x = start; x <= end + 1e-9; x += step)
            {
                double time = x * 15.0 * (1.0 + 0.05 * x);
                Console.WriteLine($"{x,-14:F1}{time,12:F1}");
            }
        }

        static void ShowWorkloadTable()
        {
            int rows = ReadInt("Кількість спеціальностей (1..15): ", 1, 15);
            int cols = ReadInt("Кількість днів (1..10): ", 1, 10);
            int[,] table = new int[rows, cols];
            Random rand = new Random();
            int[] colSums = new int[cols];
            int grandTotal = 0;

            Console.Write($"\n{"Лікар",-10}");
            for (int c = 1; c <= cols; c++) Console.Write($"{("Д" + c),6}");
            Console.WriteLine($"{"Сума",8}\n{new string('-', 10 + cols * 6 + 8)}");

            for (int r = 0; r < rows; r++)
            {
                Console.Write($"{("Л-" + (r + 1)),-10}");
                int rowSum = 0;
                for (int c = 0; c < cols; c++)
                {
                    table[r, c] = rand.Next(2, 20);
                    Console.Write($"{table[r, c],6}");
                    rowSum += table[r, c];
                    colSums[c] += table[r, c];
                }
                Console.WriteLine($"{rowSum,8}");
                grandTotal += rowSum;
            }

            Console.Write($"{"Сума",-10}");
            for (int c = 0; c < cols; c++) Console.Write($"{colSums[c],6}");
            Console.WriteLine($"{grandTotal,8}");
        }

        static bool HasActiveSpecialty()
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i]) return true;
            }
            return false;
        }

        static void PrintActiveSpecialties()
        {
            Console.WriteLine("Доступні спеціальності:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i]) Console.WriteLine($"  {catIds[i]} — {catNames[i]}");
            }
        }

        static int ReadActiveSpecialtyId()
        {
            PrintActiveSpecialties();
            while (true)
            {
                int id = ReadInt("Код спеціальності: ", 1, int.MaxValue);
                int idx = SpecialtyIndex(id);
                if (idx != -1 && catActive[idx]) return id;
                Console.WriteLine("Спеціальність не знайдена або вимкнена. Оберіть зі списку вище.");
            }
        }

        static int EditSpecialtyId(int currentId)
        {
            if (!HasActiveSpecialty()) return currentId;
            PrintActiveSpecialties();
            while (true)
            {
                Console.Write($"Код спеціальності [{currentId} — {SpecialtyName(currentId)}]: ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length == 0) return currentId;
                if (int.TryParse(input, out int id))
                {
                    int idx = SpecialtyIndex(id);
                    if (idx != -1 && catActive[idx]) return id;
                }
                Console.WriteLine("Введіть код активної спеціальності або Enter.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse((Console.ReadLine() ?? "").Trim(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(input)) return input;
                Console.WriteLine("Рядок не може бути порожнім.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy" };
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact((Console.ReadLine() ?? "").Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    return date;
                Console.WriteLine("Формат дати: дд.мм.рррр.");
            }
        }

        static string ReadTime(string prompt)
        {
            string[] formats = { "HH:mm", "H:mm" };
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact((Console.ReadLine() ?? "").Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime t))
                    return t.ToString("HH:mm", CultureInfo.InvariantCulture);
                Console.WriteLine("Формат часу: гг:хх.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (input == "так" || input == "т") return true;
                if (input == "ні" || input == "н") return false;
                Console.WriteLine("Введіть «так» або «ні».");
            }
        }

        static string EditText(string label, string current)
        {
            Console.Write($"{label} [{current}]: ");
            string input = (Console.ReadLine() ?? "").Trim();
            return input.Length > 0 ? input : current;
        }

        static int EditInt(string label, int current, int min, int max)
        {
            while (true)
            {
                Console.Write($"{label} [{current}]: ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length == 0) return current;
                if (int.TryParse(input, out int val) && val >= min && val <= max) return val;
                Console.WriteLine($"Потрібне число {min}..{max} або Enter.");
            }
        }

        static DateTime EditDate(string label, DateTime current)
        {
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy" };
            while (true)
            {
                Console.Write($"{label} [{current:dd.MM.yyyy}]: ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length == 0) return current;
                if (DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime val)) return val;
                Console.WriteLine("Формат: дд.мм.рррр або Enter.");
            }
        }

        static string EditTime(string label, string current)
        {
            string[] formats = { "HH:mm", "H:mm" };
            while (true)
            {
                Console.Write($"{label} [{current}]: ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length == 0) return current;
                if (DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime val))
                    return val.ToString("HH:mm", CultureInfo.InvariantCulture);
                Console.WriteLine("Формат: гг:хх або Enter.");
            }
        }

        static bool EditBool(string label, bool current)
        {
            while (true)
            {
                Console.Write($"{label} [{(current ? "так" : "ні")}]: ");
                string input = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (input.Length == 0) return current;
                if (input == "так" || input == "т") return true;
                if (input == "ні" || input == "н") return false;
                Console.WriteLine("Введіть «так», «ні» або Enter.");
            }
        }
    }
}
