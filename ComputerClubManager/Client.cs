namespace ComputerClubManager;

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Balance { get; private set; }

    public Client(int id, string name)
    {
        Id = id;
        Name = name;
        Balance = 0;
    }

    internal decimal ChargeUpTo(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        decimal charge = Math.Min(amount, Balance);
        Balance -= charge;
        return charge;
    }

    public bool TryDeposit(Deposit deposit)
    {
        if (deposit.Amount > decimal.MaxValue / Ruble.KopecksPerRuble - Balance)
            return false;

        Balance += deposit.Amount;
        return true;
    }
}
