namespace ComputerClubManager;

public class Computer
{
    public int Id { get; set; }
    public Tariff Tariff { get; }
    public bool IsBusy { get; set; }

    public Computer(int id, Tariff tariff)
    {
        Id = id;
        Tariff = tariff ?? throw new ArgumentNullException(nameof(tariff));
        IsBusy = false;
    }
}
