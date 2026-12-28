namespace ComputerClubManager;

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Balance { get; set; }

    public Client(int id, string name)
    {
        Id = id;
        Name = name;
        Balance = 0;
    }

    public bool TryDeposit(Deposit deposit)
    {
        if (deposit.Amount > decimal.MaxValue / Ruble.KopecksPerRuble - Balance)
            return false;

        Balance += deposit.Amount;
        return true;
    }
}
