using System.Diagnostics;

namespace ComputerClubManager;

public class Session
{
    public Client Client { get; }
    public Computer Computer { get; }
    public DateTime StartTime { get; }
    public DateTime? EndTime { get; private set; }
    public bool IsActive => EndTime is null;

    private readonly Stopwatch timer = Stopwatch.StartNew();
    public long ElapsedMilliseconds => timer.ElapsedMilliseconds;
    public decimal Paid { get; private set; }

    public Session(Client client, Computer computer)
    {
        Client = client;
        Computer = computer;
        StartTime = DateTime.Now;
        Computer.Occupy(this);
    }

    internal bool IsActiveFor(Client client) =>
        IsActive && Client.Id == client.Id;

    internal bool IsActiveOn(int computerId) =>
        IsActive && Computer.Id == computerId;

    internal decimal ChargeForElapsedMinutes(decimal minutes) =>
        ChargeToTotal(Computer.Tariff.CalculateCost(minutes));

    internal AvailableTime GetRemainingTime() =>
        new(Client.Balance, Computer.Tariff.PricePerMinute);

    private decimal ChargeToTotal(decimal totalCost)
    {
        if (!IsActive || totalCost <= Paid)
            return 0;

        decimal charge = Client.ChargeUpTo(totalCost - Paid);
        Paid += charge;
        return charge;
    }

    public bool End()
    {
        if (!IsActive)
            return false;

        timer.Stop();
        EndTime = DateTime.Now;
        Computer.Release(this);
        return true;
    }
}
