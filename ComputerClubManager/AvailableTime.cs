namespace ComputerClubManager;

public sealed class AvailableTime
{
    public decimal Minutes { get; }
    public int Seconds { get; }

    public AvailableTime(decimal balance, decimal pricePerMinute)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(balance);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pricePerMinute);
        Minutes = Math.Floor(balance / pricePerMinute);
        Seconds = (int)Math.Floor(balance % pricePerMinute * 60 / pricePerMinute);
    }

    public override string ToString() => $"{Minutes} мин. {Seconds} сек.";
}
