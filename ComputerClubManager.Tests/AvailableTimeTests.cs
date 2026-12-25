namespace ComputerClubManager.Tests;

public class AvailableTimeTests
{
    [Theory]
    [InlineData("0.01", 1, 0, 0)]
    [InlineData("1.99", 1, 0, 59)]
    [InlineData("2.00", 1, 1, 0)]
    [InlineData("2.04", 1, 1, 1)]
    [InlineData("1", 6, 0, 20)]
    [InlineData("500", 6, 166, 40)]
    [InlineData("3.50", 10, 0, 52)]
    [InlineData("240", 10, 60, 0)]
    public void StartAndShowSessions_DisplayExpectedTime(
        string balance, int computerId, int minutes, int seconds)
    {
        var club = new ComputerClub();
        var originalInput = Console.In;
        var originalOutput = Console.Out;

        using var input = new StringReader(
            $"Сергей\n1\n{balance}\n1\n{computerId}\n");

        using var output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);

            club.RegisterClient();
            club.AddBalance();
            club.StartSession();
            club.ShowSessions();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }

        string expected = $"{minutes} мин. {seconds} сек.";
        string actual = output.ToString();

        Assert.Contains($"Доступное время: {expected}", actual);
        Assert.Contains($"Осталось: {expected}", actual);
    }
}