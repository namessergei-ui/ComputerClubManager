using System.Globalization;
using System.Text.RegularExpressions;

namespace ComputerClubManager.Tests;

// Console.In и Console.Out общие для всех тестов процесса.
[CollectionDefinition("ClubConsole", DisableParallelization = true)]
public class ClubConsoleCollection { }

[Collection("ClubConsole")]
public class AvailableTimeMenuTests
{
    [Fact]
    public void TwoDeposits_CombineIntoOneFullMinute()
    {
        string output = Run("1", "Ира", "3", "1", "1,99", "3", "1", "0.01",
            "5", "1", "1", "7", "1", "0");

        Assert.Contains("Доступное время: 1 мин. 0 сек.", output);
    }

    [Fact]
    public void RejectedDeposit_DoesNotChangeAvailableTime()
    {
        string output = Run("1", "Лев", "3", "1", "5", "3", "1", "1,999",
            "5", "1", "6", "7", "6", "0");

        Assert.Contains("Укажите сумму с точностью до копеек.", output);
        Assert.Contains("Доступное время: 1 мин. 40 сек.", output);
    }

    [Fact]
    public void SimultaneousSessions_UseEachClientsOwnRate()
    {
        string output = Run("1", "Ира", "1", "Лев", "3", "1", "120",
            "3", "2", "120", "5", "1", "1", "5", "2", "10",
            "6", "7", "1", "7", "10", "0");

        Assert.Contains("Доступное время: 60 мин. 0 сек.", output);
        Assert.Contains("Доступное время: 30 мин. 0 сек.", output);
        string list = output.Split("=== Активные сессии ===")[1];
        CheckRemaining(list, "PC-01 | Ира | Standard", 2);
        CheckRemaining(list, "PC-10 | Лев | Bootcamp", 4);
    }

    [Fact]
    public void DepositDuringSession_RecalculatesRemainingTime()
    {
        string output = Run("1", "Лев", "3", "1", "60", "5", "1", "6",
            "6", "3", "1", "300", "6", "7", "6", "0");

        var lists = output.Split("=== Активные сессии ===");
        int before = CheckRemaining(lists[1], "PC-06 | Лев | VIP", 3);
        int after = CheckRemaining(lists[2], "PC-06 | Лев | VIP", 3);
        Assert.True(after > before);
    }

    private static int CheckRemaining(string list, string header, int rate)
    {
        // Берём баланс из того же снимка, чтобы тест не зависел от скорости компьютера.
        var row = Regex.Match(list, Regex.Escape(header) +
            @"\r?\nНачало: [^\r\n]+Баланс: (\d+[.,]\d+) руб\.\r?\nОсталось: (\d+) мин\. (\d+) сек\.");
        Assert.True(row.Success, list);
        decimal balance = decimal.Parse(row.Groups[1].Value.Replace(',', '.'), CultureInfo.InvariantCulture);
        int seconds = int.Parse(row.Groups[3].Value);
        Assert.InRange(seconds, 0, 59);
        int total = int.Parse(row.Groups[2].Value) * 60 + seconds;
        Assert.Equal((int)(balance * 60 / rate), total);
        return total;
    }

    private static string Run(params string[] commands)
    {
        var originalInput = Console.In;
        var originalOutput = Console.Out;
        using var input = new StringReader(string.Join("\n", commands) + "\n");
        using var output = new StringWriter();
        try
        {
            Console.SetIn(input);
            Console.SetOut(output);
            new ComputerClub().RunMenu();
            return output.ToString();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }
    }
}
