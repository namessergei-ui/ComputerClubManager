namespace ComputerClubManager;

public class ComputerClub
{
    private List<Client> clients = new List<Client>();
    private List<Computer> computers = new List<Computer>();
    private List<Session> sessions = new List<Session>();

    private decimal revenue = 0;

    private const int StandardComputerCount = 5;
    private const int VipComputerCount = 3;
    private const int BootcampComputerCount = 2;

    private const int SessionUpdateIntervalMs = 100;

    private const decimal DemoSecondsPerGameMinute = 1m;

    public ComputerClub()
    {
        AddComputers(StandardComputerCount, Tariff.Standard);
        AddComputers(VipComputerCount, Tariff.Vip);
        AddComputers(BootcampComputerCount, Tariff.Bootcamp);
    }

    private void AddComputers(int count, Tariff tariff)
    {
        for (int i = 0; i < count; i++)
            computers.Add(new Computer(computers.Count + 1, tariff));
    }

    public void ShowComputers()
    {
        Console.WriteLine("\n========== КОМПЬЮТЕРЫ КЛУБА ==========");
        Console.WriteLine($"{"Номер",-10} {"Тариф",-12} {"Руб/мин",-10} {"Статус",-10}");
        Console.WriteLine("--------------------------------------------");

        foreach (Computer computer in computers)
        {
            string status;

            if (computer.IsBusy)
            {
                status = "Занят";
            }
            else
            {
                status = "Свободен";
            }

            Console.WriteLine($"PC-{computer.Id:D2}      {computer.Tariff,-12} {computer.Tariff.PricePerMinute,-10} {status,-10}");
        }

        Console.WriteLine("--------------------------------------------");
    }

    public void RegisterClient()
    {
        Console.WriteLine("\n========== РЕГИСТРАЦИЯ КЛИЕНТА ==========");

        Console.Write("Введите имя клиента: ");
        string? name = ReadInput();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Ошибка! Имя не может быть пустым.");
            return;
        }

        int id = clients.Count + 1;

        Client client = new Client(id, name.Trim());

        clients.Add(client);

        Console.WriteLine("Клиент успешно зарегистрирован!");
        Console.WriteLine($"ID клиента: {client.Id}");
        Console.WriteLine($"Имя: {client.Name}");
        Console.WriteLine($"Баланс: {client.Balance} руб.");
    }

    public void ShowClients()
    {
        Console.WriteLine("\n========== СПИСОК КЛИЕНТОВ ==========");

        if (clients.Count == 0)
        {
            Console.WriteLine("Зарегистрированных клиентов нет.");
            return;
        }

        Console.WriteLine($"{"ID",-5} {"Имя",-20} {"Баланс",-10}");
        Console.WriteLine("---------------------------------------");

        foreach (Client client in clients)
        {
            Console.WriteLine($"{client.Id,-5} {client.Name,-20} {client.Balance,-10:F2} руб.");
        }

        Console.WriteLine("---------------------------------------");
    }

    public void AddBalance()
    {
        Console.WriteLine("\n========== ПОПОЛНЕНИЕ БАЛАНСА ==========");

        Client? client = SelectClient(showList: false);
        if (client == null)
            return;

        Console.WriteLine($"Клиент: {client.Name}");
        Console.WriteLine($"Текущий баланс: {client.Balance:F2} руб.");

        Deposit? deposit = ReadDeposit();
        if (deposit == null)
            return;

        if (!client.TryDeposit(deposit))
        {
            Console.WriteLine("Слишком большая сумма пополнения.");
            return;
        }

        Console.WriteLine("\nБаланс успешно пополнен!");
        Console.WriteLine($"Новый баланс: {client.Balance:F2} руб.");
    }

    private Client? SelectClient(bool showList)
    {
        if (clients.Count == 0)
        {
            Console.WriteLine("Зарегистрированных клиентов нет.");
            return null;
        }

        if (showList)
        {
            ShowClients();
            Console.WriteLine();
        }

        Console.Write("Введите ID клиента: ");

        if (!int.TryParse(ReadInput(), out int clientId))
        {
            Console.WriteLine("Ошибка! Введите корректный ID.");
            return null;
        }

        Client? client = clients.Find(c => c.Id == clientId);

        if (client == null)
            Console.WriteLine("Клиент с таким ID не найден.");

        return client;
    }

    private Deposit? ReadDeposit()
    {
        Console.Write("\nВведите сумму пополнения: ");

        Deposit? deposit = Deposit.Parse(ReadInput(), out string error);
        if (deposit == null)
            Console.WriteLine(error);

        return deposit;
    }

    internal static AvailableTime CalculateAvailableTime(
        decimal balance, decimal pricePerMinute) => new(balance, pricePerMinute);

    public void StartSession()
    {
        Console.WriteLine("\n========== ЗАПУСК ИГРОВОЙ СЕССИИ ==========");

        Client? client = SelectClient(showList: true);
        if (client == null || !CanStartSession(client))
            return;

        Computer? computer = SelectFreeComputer();
        if (computer == null)
            return;

        Session session = new Session(client, computer);
        sessions.Add(session);
        ShowSessionStarted(session);
    }

    private bool CanStartSession(Client client)
    {
        if (sessions.Any(s => s.Client.Id == client.Id && s.IsActive))
        {
            Console.WriteLine("У клиента уже есть активная сессия.");
            return false;
        }

        if (client.Balance <= 0)
        {
            Console.WriteLine("Недостаточно средств. Пополните баланс.");
            return false;
        }

        return true;
    }

    private Computer? SelectFreeComputer()
    {
        ShowComputers();

        Console.Write("\nВведите номер компьютера: ");

        if (!int.TryParse(ReadInput(), out int computerId))
        {
            Console.WriteLine("Ошибка! Введите корректный номер компьютера.");
            return null;
        }

        Computer? computer = computers.Find(c => c.Id == computerId);

        if (computer == null)
        {
            Console.WriteLine("Компьютер не найден.");
            return null;
        }

        if (computer.IsBusy)
        {
            Console.WriteLine("Этот компьютер уже занят.");
            return null;
        }

        return computer;
    }

    private static void ShowSessionStarted(Session session)
    {
        Client client = session.Client;
        Computer computer = session.Computer;
        AvailableTime available =
            CalculateAvailableTime(client.Balance, computer.Tariff.PricePerMinute);

        Console.WriteLine("\n========== СЕССИЯ ЗАПУЩЕНА ==========");
        Console.WriteLine($"Клиент: {client.Name}");
        Console.WriteLine($"Компьютер: PC-{computer.Id:D2}");
        Console.WriteLine($"Тариф: {computer.Tariff}");
        Console.WriteLine($"Стоимость минуты: {computer.Tariff.PricePerMinute:F2} руб.");
        Console.WriteLine($"Баланс: {client.Balance:F2} руб.");
        Console.WriteLine($"Доступное время: {available}");
        Console.WriteLine($"Время начала: {session.StartTime:HH:mm:ss}");
        Console.WriteLine("=====================================");
    }

    public void RunMenu()
    {
        Console.WriteLine($"Демо: {DemoSecondsPerGameMinute} секунда = 1 игровая минута. Данные хранятся до выхода.");
        while (true)
        {
            ShowMenu();
            string? choice = ReadInput();
            if (choice == null)
            {
                EndActiveSessions();
                break;
            }

            if (choice == "0")
            {
                if (CanExit())
                    break;
                continue;
            }

            ExecuteCommand(choice);
        }

        ShowRevenue();
    }

    private static void ShowMenu()
    {
        Console.WriteLine("""

            ========== COMPUTER CLUB ==========
            1. Зарегистрировать клиента
            2. Показать клиентов
            3. Пополнить баланс
            4. Показать компьютеры
            5. Начать игровую сессию
            6. Показать активные сессии
            7. Завершить сессию
            8. Показать выручку
            0. Выход
            """);
        Console.Write("Выберите действие: ");
    }

    private void ExecuteCommand(string choice)
    {
        switch (choice)
        {
            case "1": RegisterClient(); break;
            case "2": ShowClients(); break;
            case "3": AddBalance(); break;
            case "4": ShowComputers(); break;
            case "5": StartSession(); break;
            case "6": ShowSessions(); break;
            case "7": StopSession(); break;
            case "8": ShowRevenue(); break;
            default: Console.WriteLine("Выберите пункт от 0 до 8."); break;
        }
    }

    private bool CanExit()
    {
        if (!sessions.Any(s => s.IsActive))
            return true;

        Console.WriteLine("Сначала завершите активные сессии через пункт 7.");
        return false;
    }

    private void EndActiveSessions()
    {
        foreach (Session session in sessions.Where(s => s.IsActive))
            EndSession(session);
    }

    private string? ReadInput()
    {
        if (!sessions.Any(s => s.IsActive))
            return Console.ReadLine()?.Trim();

        Task<string?> input = Task.Run(() => Console.ReadLine());

        while (!input.Wait(SessionUpdateIntervalMs))
        {
            if (UpdateSessions())
                Console.Write("Продолжите ввод: ");
        }

        UpdateSessions();
        return input.Result?.Trim();
    }

    private bool UpdateSessions()
    {
        bool ended = false;
        foreach (Session s in sessions.Where(s => s.IsActive))
        {
            decimal minutes = s.Timer.ElapsedMilliseconds / (TimeSpan.MillisecondsPerSecond * DemoSecondsPerGameMinute);
            decimal cost = Math.Floor(minutes * s.Computer.Tariff.PricePerMinute * Ruble.KopecksPerRuble)
                / Ruble.KopecksPerRuble;
            decimal charge = Math.Min(cost - s.Paid, s.Client.Balance);

            s.Client.Balance -= charge;
            s.Paid += charge;
            revenue += charge;

            if (s.Client.Balance == 0)
            {
                EndSession(s);
                ended = true;
            }
        }
        return ended;
    }

    private void StopSession()
    {
        ShowSessions();
        if (!sessions.Any(s => s.IsActive))
            return;

        Console.Write($"Введите номер компьютера (1–{computers.Count}): ");
        if (!int.TryParse(ReadInput(), out int id))
        {
            Console.WriteLine("Введите номер компьютера цифрами.");
            return;
        }

        Session? session = sessions.Find(s => s.IsActive && s.Computer.Id == id);
        if (session == null)
        {
            Console.WriteLine("На этом компьютере нет активной сессии.");
            return;
        }

        EndSession(session);
    }

    public void ShowRevenue()
    {
        Console.WriteLine($"Выручка клуба: {revenue:F2} руб.");
    }

    public void ShowSessions()
    {
        Console.WriteLine("\n=== Активные сессии ===");

        if (!sessions.Any(s => s.IsActive))
        {
            Console.WriteLine("Активных сессий нет.");
            return;
        }

        foreach (Session s in sessions.Where(s => s.IsActive))
        {
            Console.WriteLine($"PC-{s.Computer.Id:D2} | {s.Client.Name} | {s.Computer.Tariff}");
            Console.WriteLine($"Начало: {s.StartTime:HH:mm:ss} | Оплачено: {s.Paid:F2} руб. | Баланс: {s.Client.Balance:F2} руб.");
            AvailableTime remaining =
                CalculateAvailableTime(s.Client.Balance, s.Computer.Tariff.PricePerMinute);
            Console.WriteLine($"Осталось: {remaining}");
        }
    }

    private void EndSession(Session session)
    {
        if (!session.End())
            return;

        Console.WriteLine($"\nPC-{session.Computer.Id:D2} свободен. Оплачено: {session.Paid:F2} руб.");
        Console.WriteLine($"Остаток на счёте: {session.Client.Balance:F2} руб.");
    }
}
