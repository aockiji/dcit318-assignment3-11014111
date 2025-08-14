using FinanceManagementSystem.Interfaces;
using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Processors
{
    internal class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine("Crypto wallet transaction processed:");
            Console.WriteLine($"ID: {transaction.ID}, Date: {transaction.Date}, Amount: {transaction.Amount}, Category: {transaction.Category}");
        }
    }
}