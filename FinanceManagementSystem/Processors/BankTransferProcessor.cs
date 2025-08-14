using FinanceManagementSystem.Interfaces;
using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Processors
{
    internal class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine("Bank transfer processed:");
            Console.WriteLine($"ID: {transaction.ID}, Date: {transaction.Date}, Amount: {transaction.Amount}, Category: {transaction.Category}");
        }
    }
}
