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

        const int UserCapacity = 50;
        static readonly int[] userIds = new int[UserCapacity];
        static readonly string[] logins = new string[UserCapacity];
        static readonly int[] hashes = new int[UserCapacity];
        static readonly string[] fullNames = new string[UserCapacity];
        static readonly string[] roles = new string[UserCapacity];
        static readonly bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;
        static int currentUserIndex = -1;
        static bool hasUnsavedChanges = false;
        const string CsvSeparator = ";";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.WriteLine($"Папка файлів даних: {AppContext.BaseDirectory}");
            LoadAll();
            EnsureDefaultAdmin();

            bool running = true;
            while (running)
            {
                if (currentUserIndex == -1)
                {
                    if (!AuthenticateUser()) break;
                    continue;
                }

                ShowMenu();
                string? choice = Console.ReadLine();
                if (choice == null) break;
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
                    case "11": RunEncodingExperiment(); Pause(); break;
                    case "12": ChangePassword(); Pause(); break;
                    case "13": currentUserIndex = -1; Console.WriteLine("Ви вийшли з акаунта."); Pause(); break;
                    case "14": if (RequireAdmin()) SaveAll(); Pause(); break;
                    case "15": if (RequireAdmin()) LoadAll(); Pause(); break;
                    case "16": CsvMenu(); Pause(); break;
                    case "0": ConfirmSaveBeforeExit(); running = false; Console.WriteLine("До побачення!"); break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            bool isAdmin = currentUserIndex >= 0 && roles[currentUserIndex] == "адміністратор";
            Console.WriteLine($"=== Поліклініка ({fullNames[currentUserIndex]} — {roles[currentUserIndex]}) ===");
            Console.WriteLine("1 — показати всі записи");
            if (isAdmin) Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — знайти запис за умовою");
            if (isAdmin)
            {
                Console.WriteLine("4 — змінити запис за номером");
                Console.WriteLine("5 — видалити запис за номером");
            }
            Console.WriteLine("6 — зведена таблиця (спеціальності × місяці)");
            Console.WriteLine("7 — підсумки за всіма записами");
            if (isAdmin)
            {
                Console.WriteLine("8 — довідник спеціальностей");
                Console.WriteLine("9 — заповнити тестовими даними (6 талонів)");
            }
            Console.WriteLine("10 — довідка про програму");
            Console.WriteLine("11 — дослід із кодами символів (Unicode / UTF-8)");
            Console.WriteLine("12 — змінити пароль");
            Console.WriteLine("13 — вийти з акаунта");
            if (isAdmin)
            {
                Console.WriteLine("14 — зберегти всі дані у файли");
                Console.WriteLine("15 — завантажити всі дані з файлів");
                Console.WriteLine("16 — експорт та імпорт CSV");
            }
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static bool RequireAdmin()
        {
            if (currentUserIndex >= 0 && roles[currentUserIndex] == "адміністратор") return true;
            Console.WriteLine("Доступ заборонено: потрібні права адміністратора.");
            return false;
        }

        static void ChangePassword()
        {
            string current = ReadPassword("Поточний пароль: ");
            if (PasswordHash(current) != hashes[currentUserIndex])
            {
                Console.WriteLine("Неправильний поточний пароль.");
                return;
            }

            string nextPass = ReadPassword("Новий пароль (мін. 4 символи): ");
            if (nextPass.Length < 4)
            {
                Console.WriteLine("Пароль закороткий (потрібно щонайменше 4 символи).");
                return;
            }

            string confirm = ReadPassword("Підтвердіть новий пароль: ");
            if (nextPass != confirm)
            {
                Console.WriteLine("Паролі не збігаються.");
                return;
            }

            hashes[currentUserIndex] = PasswordHash(nextPass);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        static void ConfirmSaveBeforeExit()
        {
            if (!hasUnsavedChanges) return;
            if (ReadBool("Є незбережені зміни. Зберегти перед виходом? (так/ні): "))
            {
                SaveAll();
            }
        }

        static void EnsureDefaultAdmin()
        {
            if (userCount > 0) return;
            userIds[0] = nextUserId++;
            logins[0] = "admin";
            hashes[0] = PasswordHash("admin");
            fullNames[0] = "Головний реєстратор";
            roles[0] = "адміністратор";
            userActive[0] = true;
            userCount = 1;
        }

        static bool AuthenticateUser()
        {
            Console.WriteLine("=== Поліклініка: вхід у систему ===");
            Console.WriteLine("1 — увійти\n2 — зареєструватися\n0 — вихід");
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();
            if (choice == null) return false;
            Console.WriteLine();

            if (choice == "1")
            {
                int idx = Login();
                if (idx >= 0)
                {
                    currentUserIndex = idx;
                    Console.WriteLine($"Вітаємо, {fullNames[idx]} ({roles[idx]})!");
                    Pause();
                }
                else
                {
                    Pause();
                }
                return true;
            }
            if (choice == "2")
            {
                Register();
                Pause();
                return true;
            }
            if (choice == "0")
            {
                ConfirmSaveBeforeExit();
                Console.WriteLine("До побачення!");
                return false;
            }

            Console.WriteLine("Немає такого пункту.");
            Pause();
            return true;
        }

        static bool Register()
        {
            if (userCount >= UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadText("Логін (3–20 символів): ", 3, 20, false);
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (мін. 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий (потрібно щонайменше 4 символи).");
                return false;
            }

            string fullName = ReadText("Прізвище та ім'я: ", 2, 60, true);
            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Користувача {login} створено (роль: користувач). Тепер увійдіть.");
            return true;
        }

        static int Login()
        {
            string login = ReadText("Логін: ", 1, 20, false);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase) && hashes[i] == hash && userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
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
            if (Console.IsInputRedirected)
            {
                return Console.ReadLine() ?? "";
            }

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
                password += key.KeyChar;
                Console.Write("*");
            }
        }

        static void RunEncodingExperiment()
        {
            Console.Write("Введіть рядок для досліду (латиниця, кирилиця, емодзі): ");
            string text = Console.ReadLine() ?? "";
            if (text.Length == 0)
            {
                Console.WriteLine("Рядок порожній.");
                return;
            }

            Console.WriteLine($"\n{"Символ",-8}{"Код (Unicode)",14}{"Байтів (UTF-8)",16}\n{new string('-', 38)}");
            for (int i = 0; i < text.Length; i++)
            {
                string symbol;
                int code;
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    symbol = text.Substring(i, 2);
                    code = char.ConvertToUtf32(text[i], text[i + 1]);
                    i++;
                }
                else
                {
                    symbol = text[i].ToString();
                    code = (int)text[i];
                }
                int bytes = Encoding.UTF8.GetByteCount(symbol);
                Console.WriteLine($"{symbol,-8}{code,14}{bytes,16}");
            }

            Console.WriteLine(new string('-', 38));
            Console.WriteLine($"Довжина (char): {text.Length}, розмір у UTF-8: {Encoding.UTF8.GetByteCount(text)} байт(ів).");
        }

        static void AddTicket()
        {
            if (!RequireAdmin()) return;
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

            string ticketNumber = ReadText("Номер талона (наприклад, Т-101): ", 2, 20, false);
            string patientName = ReadText("Прізвище пацієнта: ", 2, 60, true);
            int specialtyId = ReadActiveSpecialtyId();
            string room = ReadText("Кабінет (наприклад, 204): ", 1, 25, false);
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
            hasUnsavedChanges = true;
            Console.WriteLine($"Додано талон №{ids[count - 1]} ({ticketNumber}) для пацієнта {patientName}.");
        }

        static void SeedTickets()
        {
            if (!RequireAdmin()) return;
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

            hasUnsavedChanges = true;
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

        static string Fit(string value, int width)
        {
            if (value.Length <= width) return value.PadRight(width);
            return value.Substring(0, width - 1) + "…";
        }

        static void PrintTicketRow(int i)
        {
            string mark = attended[i] ? "так" : "ні";
            Console.WriteLine($"{ids[i],4}  {Fit(ticketNumbers[i], 8)}  {Fit(patientNames[i], 16)}  {Fit(SpecialtyName(specialtyIds[i]), 16)}  {Fit(rooms[i], 7)}  {dates[i],-12:dd.MM.yyyy}{times[i],-7}{mark,8}");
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
            if (!RequireAdmin()) return;
            Console.WriteLine("=== Довідник спеціальностей ===");
            Console.WriteLine("1 — показати всі спеціальності\n2 — додати спеціальність\n3 — вимкнути / увімкнути спеціальність");
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();
            if (choice == null) return;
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
                Console.WriteLine($"{catIds[i],4}  {Fit(catNames[i], 20)}  {status,-10}");
            }
        }

        static void AddSpecialty()
        {
            if (catCount >= CatCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }

            string name = ReadText("Назва спеціальності: ", 2, 60, true);
            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Така спеціальність уже є в довіднику.");
                    return;
                }
            }

            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            hasUnsavedChanges = true;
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
            hasUnsavedChanges = true;
            Console.WriteLine($"Спеціальність «{catNames[idx]}» тепер {(catActive[idx] ? "активна" : "вимкнена")}.");
        }

        static void SearchTicketsMenu()
        {
            if (count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("1 — за частиною прізвища пацієнта\n2 — за діапазоном коду спеціальності\n3 — за всіма текстовими полями");
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();
            if (choice == null) return;
            Console.WriteLine();

            if (choice == "1") SearchByPatient();
            else if (choice == "2") SearchBySpecialtyRange();
            else if (choice == "3") SearchByAllTextFields();
            else Console.WriteLine("Немає такого пункту.");
        }

        static void SearchByPatient()
        {
            Console.Write("Введіть частину прізвища: ");
            string query = Normalize(Console.ReadLine());
            if (query.Length == 0)
            {
                Console.WriteLine("Нічого шукати.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (patientNames[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (found == 0) PrintTableHeader();
                    PrintTicketRow(i);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            else Console.WriteLine($"{new string('-', 88)}\nЗнайдено записів: {found}.");
        }

        static bool MatchesText(string field, string query, bool startsWithOnly)
        {
            return startsWithOnly
                ? field.StartsWith(query, StringComparison.OrdinalIgnoreCase)
                : field.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void SearchByAllTextFields()
        {
            Console.WriteLine("Режим пошуку:\n1 — будь-де в рядку\n2 — тільки з початку значення");
            int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            bool startsWithOnly = mode == 2;

            Console.Write("Введіть пошуковий запит: ");
            string query = Normalize(Console.ReadLine());
            if (query.Length == 0)
            {
                Console.WriteLine("Нічого шукати.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string specName = SpecialtyName(specialtyIds[i]);
                string matched = "";

                if (MatchesText(ticketNumbers[i], query, startsWithOnly)) matched += "Номер талона";
                if (MatchesText(patientNames[i], query, startsWithOnly)) matched += (matched.Length > 0 ? ", " : "") + "Прізвище";
                if (MatchesText(specName, query, startsWithOnly)) matched += (matched.Length > 0 ? ", " : "") + "Спеціальність";
                if (MatchesText(rooms[i], query, startsWithOnly)) matched += (matched.Length > 0 ? ", " : "") + "Кабінет";

                if (matched.Length > 0)
                {
                    if (found == 0) PrintTableHeader();
                    PrintTicketRow(i);
                    Console.WriteLine($"      Збіг у полі: {matched}");
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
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
            if (!RequireAdmin()) return;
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
            ticketNumbers[index] = EditText("Номер талона", ticketNumbers[index], 2, 20, false);
            patientNames[index] = EditText("Прізвище пацієнта", patientNames[index], 2, 60, true);
            specialtyIds[index] = EditSpecialtyId(specialtyIds[index]);
            rooms[index] = EditText("Кабінет", rooms[index], 1, 25, false);
            dates[index] = EditDate("Дата (дд.мм.рррр)", dates[index]);
            times[index] = EditTime("Час (гг:хх)", times[index]);
            attended[index] = EditBool("Чи прийшов пацієнт (так/ні)", attended[index]);
            hasUnsavedChanges = true;
            Console.WriteLine($"Талон №{id} оновлено.");
        }

        static void DeleteTicket(ref int recordCount)
        {
            if (!RequireAdmin()) return;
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
            hasUnsavedChanges = true;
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
                Console.Write($"{Fit(catNames[i], 16)}  ");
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
            Console.WriteLine("Сутності: Талон до лікаря, Спеціальність лікаря (довідник), Користувач.");
            Console.WriteLine("Поля талона: Номер талона (string), Прізвище (string), Спеціальність (int),");
            Console.WriteLine("             Кабінет (string), Дата (DateTime), Час (string), Чи прийшов (bool).");
            Console.WriteLine("Підсумкова величина: кількість пропущених талонів.");
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static bool SaveRecords()
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";"
                    + ticketNumbers[i] + ";"
                    + patientNames[i] + ";"
                    + specialtyIds[i] + ";"
                    + rooms[i] + ";"
                    + dates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";"
                    + times[i] + ";"
                    + attended[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено талонів: {count}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти талони: {e.Message}");
                return false;
            }
        }

        static void LoadRecords()
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл records.txt не знайдено, починаємо з порожнього сховища талонів.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0;
            nextId = 1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count >= Capacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 8) continue;

                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[3], out int specId)) continue;
                if (!DateTime.TryParseExact(parts[5], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)) continue;
                if (!bool.TryParse(parts[7], out bool isAttended)) continue;

                ids[count] = id;
                ticketNumbers[count] = parts[1];
                patientNames[count] = parts[2];
                specialtyIds[count] = specId;
                rooms[count] = parts[4];
                dates[count] = date;
                times[count] = parts[6];
                attended[count] = isAttended;
                count++;
                if (id >= nextId) nextId = id + 1;
            }

            Console.WriteLine($"Завантажено талонів: {count}.");
        }

        static bool SaveCategories()
        {
            string path = PathTo("categories.txt");
            string[] lines = new string[catCount];
            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i] + ";" + catNames[i] + ";" + catActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено спеціальностей: {catCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти довідник: {e.Message}");
                return false;
            }
        }

        static void LoadCategories()
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл categories.txt не знайдено, починаємо з порожнього довідника.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            catCount = 0;
            nextCatId = 1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (catCount >= CatCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3) continue;
                if (!int.TryParse(parts[0], out int id)) continue;
                if (!bool.TryParse(parts[2], out bool isActive)) continue;

                catIds[catCount] = id;
                catNames[catCount] = parts[1];
                catActive[catCount] = isActive;
                catCount++;
                if (id >= nextCatId) nextCatId = id + 1;
            }

            Console.WriteLine($"Завантажено спеціальностей: {catCount}.");
        }

        static bool SaveUsers()
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i] + ";" + logins[i] + ";" + hashes[i] + ";" + fullNames[i] + ";" + roles[i] + ";" + userActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
                return false;
            }
        }

        static void LoadUsers()
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл users.txt не знайдено, буде створено адміністратора за замовчуванням.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            userCount = 0;
            nextUserId = 1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount >= UserCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6) continue;
                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[2], out int hash)) continue;
                if (!bool.TryParse(parts[5], out bool isActive)) continue;

                userIds[userCount] = id;
                logins[userCount] = parts[1];
                hashes[userCount] = hash;
                fullNames[userCount] = parts[3];
                roles[userCount] = parts[4];
                userActive[userCount] = isActive;
                userCount++;
                if (id >= nextUserId) nextUserId = id + 1;
            }

            Console.WriteLine($"Завантажено користувачів: {userCount}.");
        }

        static void SaveAll()
        {
            bool okCat = SaveCategories();
            bool okRec = SaveRecords();
            bool okUsr = SaveUsers();
            if (okCat && okRec && okUsr)
            {
                hasUnsavedChanges = false;
            }
        }

        static void LoadAll()
        {
            // Спочатку довідник, потім записи, потім користувачі
            try
            {
                LoadCategories();
                LoadRecords();
                LoadUsers();
                hasUnsavedChanges = false;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Помилка читання файлів: {e.Message}");
            }
        }

        static string EscapeCsv(string? value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(CsvSeparator) || value.Contains("\"") || value.Contains("\n");
            if (!needQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static void ExportCsv()
        {
            if (!RequireAdmin()) return;

            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];
            lines[0] = string.Join(CsvSeparator, "Номер", "Талон", "Прізвище", "Код спеціальності", "Кабінет", "Дата", "Час", "Прийшов");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(),
                    EscapeCsv(ticketNumbers[i]),
                    EscapeCsv(patientNames[i]),
                    specialtyIds[i].ToString(),
                    EscapeCsv(rooms[i]),
                    dates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    EscapeCsv(times[i]),
                    attended[i].ToString());
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів у CSV: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку для збереження файлу не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис у файл records.csv.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel.");
            }
        }

        static string[] SplitCsvLine(string line, char sep)
        {
            string[] temp = new string[20];
            int fieldCount = 0;
            StringBuilder current = new StringBuilder();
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
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == sep)
                    {
                        if (fieldCount < temp.Length) temp[fieldCount++] = current.ToString();
                        current.Clear();
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }

            if (fieldCount < temp.Length) temp[fieldCount++] = current.ToString();
            string[] result = new string[fieldCount];
            for (int i = 0; i < fieldCount; i++) result[i] = temp[i];
            return result;
        }

        static void ImportCsv()
        {
            if (!RequireAdmin()) return;

            Console.WriteLine("Режим імпорту CSV:\n1 — додати до наявних записів\n2 — замінити все сховище");
            int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            string path = PathTo("records.csv");

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Помилка: файл records.csv не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку з файлом не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання файлу records.csv.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в іншій програмі.");
                return;
            }

            if (lines.Length == 0)
            {
                Console.WriteLine("Файл records.csv порожній.");
                return;
            }

            if (mode == 2)
            {
                count = 0;
                nextId = 1;
            }

            int startIndex = 0;
            string[] firstParts = SplitCsvLine(lines[0], CsvSeparator[0]);
            if (firstParts.Length > 0 && !int.TryParse(firstParts[0].Trim(), out _))
            {
                startIndex = 1; // перший рядок є заголовком
            }

            int readRows = 0;
            int acceptedRows = 0;
            int rejectedRows = 0;
            int overflowRows = 0;
            string[] errors = new string[lines.Length];

            for (int i = startIndex; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                readRows++;

                if (count >= Capacity)
                {
                    overflowRows++;
                    continue;
                }

                string[] parts = SplitCsvLine(lines[i], CsvSeparator[0]);
                if (parts.Length != 8)
                {
                    errors[rejectedRows++] = $"  рядок {i + 1}: полів {parts.Length} замість 8";
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id))
                {
                    errors[rejectedRows++] = $"  рядок {i + 1}: «{parts[0]}» не є числом";
                    continue;
                }

                string ticketNum = Normalize(parts[1]);
                string patient = Normalize(parts[2]);
                if (ticketNum.Length == 0 || patient.Length == 0)
                {
                    errors[rejectedRows++] = $"  рядок {i + 1}: порожній номер талона або прізвище";
                    continue;
                }

                if (!int.TryParse(parts[3].Trim(), out int specId))
                {
                    errors[rejectedRows++] = $"  рядок {i + 1}: код спеціальності «{parts[3]}» не є числом";
                    continue;
                }

                if (!DateTime.TryParseExact(parts[5].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    errors[rejectedRows++] = $"  рядок {i + 1}: дата «{parts[5]}» не існує або має невірний формат";
                    continue;
                }

                if (!bool.TryParse(parts[7].Trim(), out bool isAttended))
                {
                    errors[rejectedRows++] = $"  рядок {i + 1}: значення явки «{parts[7]}» не є True/False";
                    continue;
                }

                ids[count] = mode == 1 ? nextId : id;
                ticketNumbers[count] = ticketNum;
                patientNames[count] = patient;
                specialtyIds[count] = specId;
                rooms[count] = Normalize(parts[4]);
                dates[count] = date;
                times[count] = Normalize(parts[6]);
                attended[count] = isAttended;
                count++;

                if (mode == 1) nextId++;
                else if (id >= nextId) nextId = id + 1;
                acceptedRows++;
            }

            if (acceptedRows > 0) hasUnsavedChanges = true;

            Console.WriteLine($"\nПрочитано рядків: {readRows}");
            Console.WriteLine($"Прийнято: {acceptedRows}");
            Console.WriteLine($"Відкинуто: {rejectedRows}");
            for (int i = 0; i < rejectedRows; i++)
            {
                Console.WriteLine(errors[i]);
            }
            if (overflowRows > 0)
            {
                Console.WriteLine($"Не помістилося через переповнення (ліміт {Capacity}): {overflowRows}");
            }
        }

        static void CsvMenu()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("=== Робота з CSV ===");
            Console.WriteLine("1 — експорт талонів у records.csv\n2 — імпорт талонів із records.csv");
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();
            if (choice == null) return;
            Console.WriteLine();

            if (choice == "1") ExportCsv();
            else if (choice == "2") ImportCsv();
            else Console.WriteLine("Немає такого пункту.");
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

        static string Normalize(string? input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        static bool LooksLikeName(string value)
        {
            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c)) letters++;
                else if (c != ' ' && c != '-' && c != '\'') return false;
            }
            return letters >= 2;
        }

        static string ReadText(string prompt, int minLength = 1, int maxLength = 100, bool nameOnly = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (value.Length < minLength)
                {
                    Console.WriteLine($"Потрібно щонайменше {minLength} символи(ів).");
                    continue;
                }
                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Не більше {maxLength} символів.");
                    continue;
                }
                if (nameOnly && !LooksLikeName(value))
                {
                    Console.WriteLine("Дозволені лише літери, пробіл, дефіс і апостроф (мінімум 2 літери).");
                    continue;
                }
                return value;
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

        static string EditText(string label, string current, int minLength, int maxLength, bool nameOnly)
        {
            while (true)
            {
                Console.Write($"{label} [{current}]: ");
                string input = Normalize(Console.ReadLine());
                if (input.Length == 0) return current;
                if (input.Length < minLength || input.Length > maxLength)
                {
                    Console.WriteLine($"Довжина має бути від {minLength} до {maxLength} символів або Enter.");
                    continue;
                }
                if (nameOnly && !LooksLikeName(input))
                {
                    Console.WriteLine("Дозволені лише літери, пробіл, дефіс і апостроф (мінімум 2 літери) або Enter.");
                    continue;
                }
                return input;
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
