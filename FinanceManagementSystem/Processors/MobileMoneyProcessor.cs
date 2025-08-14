using FinanceManagementSystem.Interfaces;
using FinanceManagementSystem.Models;
namespace FinanceManagementSystem.Processors
{
    internal class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine("Mobile money transfer processed:");
            Console.WriteLine($"ID: {transaction.ID}, Date: {transaction.Date}, Amount: {transaction.Amount}, Category: {transaction.Category}");
        }
    }
}
