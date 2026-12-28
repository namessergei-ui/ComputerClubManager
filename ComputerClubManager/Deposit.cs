using System.Globalization;

namespace ComputerClubManager;

public sealed class Deposit
{
    public decimal Amount { get; }

    private Deposit(decimal amount) => Amount = amount;

    public static Deposit? Parse(string? input, out string error)
    {
        string? value = input?.Replace(',', '.');
        if (!decimal.TryParse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out decimal amount))
            error = "Ошибка! Введите корректную сумму.";
        else if (amount <= 0)
            error = "Сумма пополнения должна быть больше нуля.";
        else if (decimal.Round(amount, Ruble.DecimalPlaces) != amount)
            error = "Укажите сумму с точностью до копеек.";
        else
        {
            error = string.Empty;
            return new Deposit(amount);
        }

        return null;
    }
}
