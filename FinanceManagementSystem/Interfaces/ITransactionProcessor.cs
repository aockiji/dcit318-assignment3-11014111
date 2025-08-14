using FinanceManagementSystem.Models;

namespace FinanceManagementSystem.Interfaces
{
    internal interface ITransactionProcessor
    {
        public void Process(Transaction transaction);
    }
}
