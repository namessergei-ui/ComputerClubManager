namespace ComputerClubManager;

public class Computer
{
    public int Id { get; set; }
    public string Tariff { get; set; }
    public decimal PricePerMinute { get; set; }
    public bool IsBusy { get; set; }

    public Computer(int id, string tariff, decimal pricePerMinute)
    {
        Id = id;
        Tariff = tariff;
        PricePerMinute = pricePerMinute;
        IsBusy = false;
    }
}