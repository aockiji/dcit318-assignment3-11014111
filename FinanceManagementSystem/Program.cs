namespace FinanceManagementSystem;

public class Program
{
    static void Main()
    {
        var financeApp = new FinanceApp();
        financeApp.Run();
        Console.WriteLine("Finance management operations completed.");
    }
}