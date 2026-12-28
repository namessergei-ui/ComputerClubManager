namespace ComputerClubManager;

public class Computer
{
    public int Id { get; set; }
    public Tariff Tariff { get; }
    private Session? currentSession;
    public bool IsBusy => currentSession != null;

    public Computer(int id, Tariff tariff)
    {
        Id = id;
        Tariff = tariff ?? throw new ArgumentNullException(nameof(tariff));
    }

    internal void Occupy(Session session)
    {
        if (IsBusy || session.Computer != this || !session.IsActive)
            throw new InvalidOperationException("Невозможно занять компьютер этой сессией.");

        currentSession = session;
    }

    internal void Release(Session session)
    {
        if (currentSession != session || session.IsActive)
            throw new InvalidOperationException("Сначала завершите текущую сессию.");

        currentSession = null;
    }
}
