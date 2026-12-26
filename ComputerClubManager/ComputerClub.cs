using System.Globalization;

namespace ComputerClubManager;

public class ComputerClub
{
    private List<Client> clients = new List<Client>();
    private List<Computer> computers = new List<Computer>();
    private List<Session> sessions = new List<Session>();

    private decimal revenue = 0;

    public ComputerClub()
    {
        for (int i = 1; i <= 5; i++)
        {
            computers.Add(new Computer(i, "Standard", 2m));
        }

        for (int i = 6; i <= 8; i++)
        {
            computers.Add(new Computer(i, "VIP", 3m));
        }

        for (int i = 9; i <= 10; i++)
        {
            computers.Add(new Computer(i, "Bootcamp", 4m));
        }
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

            Console.WriteLine($"PC-{computer.Id:D2}      {computer.Tariff,-12} {computer.PricePerMinute,-10} {status,-10}");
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

        if (clients.Count == 0)
        {
            Console.WriteLine("Зарегистрированных клиентов нет.");
            return;
        }

        Console.Write("Введите ID клиента: ");

        if (!int.TryParse(ReadInput(), out int clientId))
        {
            Console.WriteLine("Ошибка! Введите корректный ID.");
            return;
        }

        Client? client = clients.Find(c => c.Id == clientId);

        if (client == null)
        {
            Console.WriteLine("Клиент с таким ID не найден.");
            return;
        }

        Console.WriteLine($"Клиент: {client.Name}");
        Console.WriteLine($"Текущий баланс: {client.Balance:F2} руб.");

        Console.Write("\nВведите сумму пополнения: ");

        string? value = ReadInput()?.Replace(',', '.');
        if (!decimal.TryParse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out decimal amount))
        {
            Console.WriteLine("Ошибка! Введите корректную сумму.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Сумма пополнения должна быть больше нуля.");
            return;
        }

        if (decimal.Round(amount, 2) != amount)
        {
            Console.WriteLine("Укажите сумму с точностью до копеек.");
            return;
        }

        if (amount > decimal.MaxValue / 100m - client.Balance)
        {
            Console.WriteLine("Слишком большая сумма пополнения.");
            return;
        }

        client.Balance += amount;

        Console.WriteLine("\nБаланс успешно пополнен!");
        Console.WriteLine($"Новый баланс: {client.Balance:F2} руб.");
    }

    internal static (decimal Minutes, decimal Seconds) CalculateAvailableTime(
        decimal balance, decimal pricePerMinute)
    {
        decimal minutes = Math.Floor(balance / pricePerMinute);
        decimal seconds = Math.Floor(balance % pricePerMinute * 60 / pricePerMinute);
        return (minutes, seconds);
    }

    public void StartSession()
    {
        Console.WriteLine("\n========== ЗАПУСК ИГРОВОЙ СЕССИИ ==========");

        if (clients.Count == 0)
        {
            Console.WriteLine("Зарегистрированных клиентов нет.");
            return;
        }

        ShowClients();

        Console.Write("\nВведите ID клиента: ");

        if (!int.TryParse(ReadInput(), out int clientId))
        {
            Console.WriteLine("Ошибка! Введите корректный ID.");
            return;
        }

        Client? client = clients.Find(c => c.Id == clientId);

        if (client == null)
        {
            Console.WriteLine("Клиент с таким ID не найден.");
            return;
        }

        if (sessions.Any(s => s.Client.Id == clientId && s.IsActive))
        {
            Console.WriteLine("У клиента уже есть активная сессия.");
            return;
        }

        if (client.Balance <= 0)
        {
            Console.WriteLine("Недостаточно средств. Пополните баланс.");
            return;
        }

        ShowComputers();

        Console.Write("\nВведите номер компьютера: ");

        if (!int.TryParse(ReadInput(), out int computerId))
        {
            Console.WriteLine("Ошибка! Введите корректный номер компьютера.");
            return;
        }

        Computer? computer = computers.Find(c => c.Id == computerId);

        if (computer == null)
        {
            Console.WriteLine("Компьютер не найден.");
            return;
        }

        if (computer.IsBusy)
        {
            Console.WriteLine("Этот компьютер уже занят.");
            return;
        }

        Session session = new Session(client, computer);

        sessions.Add(session);

        var (availableMinutes, availableSeconds) =
            CalculateAvailableTime(client.Balance, computer.PricePerMinute);

        Console.WriteLine("\n========== СЕССИЯ ЗАПУЩЕНА ==========");
        Console.WriteLine($"Клиент: {client.Name}");
        Console.WriteLine($"Компьютер: PC-{computer.Id:D2}");
        Console.WriteLine($"Тариф: {computer.Tariff}");
        Console.WriteLine($"Стоимость минуты: {computer.PricePerMinute:F2} руб.");
        Console.WriteLine($"Баланс: {client.Balance:F2} руб.");
        Console.WriteLine($"Доступное время: {availableMinutes} мин. {availableSeconds} сек.");
        Console.WriteLine($"Время начала: {session.StartTime:HH:mm:ss}");
        Console.WriteLine("=====================================");
    }

    public void RunMenu()
    {
        Console.WriteLine("Демо: 1 секунда = 1 игровая минута. Данные хранятся до выхода.");
        while (true)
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

            switch (ReadInput())
            {
                case "1": RegisterClient(); break;
                case "2": ShowClients(); break;
                case "3": AddBalance(); break;
                case "4": ShowComputers(); break;
                case "5": StartSession(); break;
                case "6": ShowSessions(); break;
                case "7": StopSession(); break;
                case "8": ShowRevenue(); break;
                case "0":
                    if (sessions.Any(s => s.IsActive))
                    {
                        Console.WriteLine("Сначала завершите активные сессии через пункт 7.");
                        break;
                    }
                    ShowRevenue();
                    return;
                case null:
                    foreach (Session s in sessions.Where(s => s.IsActive))
                        EndSession(s);
                    ShowRevenue();
                    return;
                default: Console.WriteLine("Выберите пункт от 0 до 8."); break;
            }
        }
    }

    private string? ReadInput()
    {
        if (!sessions.Any(s => s.IsActive))
            return Console.ReadLine()?.Trim();

        Task<string?> input = Task.Run(() => Console.ReadLine());

        while (!input.Wait(100))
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
            decimal minutes = s.Timer.ElapsedMilliseconds / 1000m;
            decimal cost = Math.Floor(minutes * s.Computer.PricePerMinute * 100m) / 100m;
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

        Console.Write("Введите номер компьютера (1–10): ");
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
            var (minutes, seconds) =
                CalculateAvailableTime(s.Client.Balance, s.Computer.PricePerMinute);
            Console.WriteLine($"Осталось: {minutes} мин. {seconds} сек.");
        }
    }

    private void EndSession(Session session)
    {
        if (!session.IsActive)
            return;

        session.Timer.Stop();
        session.EndTime = DateTime.Now;
        session.IsActive = false;
        session.Computer.IsBusy = false;

        Console.WriteLine($"\nPC-{session.Computer.Id:D2} свободен. Оплачено: {session.Paid:F2} руб.");
        Console.WriteLine($"Остаток на счёте: {session.Client.Balance:F2} руб.");
    }
}
