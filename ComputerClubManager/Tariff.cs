namespace ComputerClubManager;

public sealed class Tariff
{
    public static Tariff Standard { get; } = new("Standard", 2m);
    public static Tariff Vip { get; } = new("VIP", 3m);
    public static Tariff Bootcamp { get; } = new("Bootcamp", 4m);

    public string Name { get; }
    public decimal PricePerMinute { get; }

    private Tariff(string name, decimal pricePerMinute)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pricePerMinute);
        Name = name;
        PricePerMinute = pricePerMinute;
    }

    internal decimal CalculateCost(decimal minutes) =>
        Math.Floor(minutes * PricePerMinute * Ruble.KopecksPerRuble)
        / Ruble.KopecksPerRuble;

    public override string ToString() => Name;
}
