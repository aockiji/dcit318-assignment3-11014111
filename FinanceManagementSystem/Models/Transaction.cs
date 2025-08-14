namespace FinanceManagementSystem.Models
{
    public record Transaction(
        int ID,
        DateTime Date,
        decimal Amount,
        string Category
    );
    
}
