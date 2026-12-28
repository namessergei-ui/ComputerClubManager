using System.Diagnostics;

namespace ComputerClubManager;

public class Session
{
    public Client Client { get; set; }
    public Computer Computer { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsActive { get; set; }

    private readonly Stopwatch timer = Stopwatch.StartNew();
    public long ElapsedMilliseconds => timer.ElapsedMilliseconds;
    public decimal Paid { get; private set; }

    public Session(Client client, Computer computer)
    {
        Client = client;
        Computer = computer;
        StartTime = DateTime.Now;
        EndTime = null;
        IsActive = true;
        Computer.IsBusy = true;
    }

    internal decimal ChargeToTotal(decimal totalCost)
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
        IsActive = false;
        Computer.IsBusy = false;
        return true;
    }
}
